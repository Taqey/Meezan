"""Model-agnostic provider interface for EGX financial statement extraction.

Any AI model — Gemini Free Tier, local Ollama (qwen2.5vl), vLLM, OpenRouter,
or a custom fine-tuned FastAPI/PyTorch model — plugs into the exact same
`ExtractionRequest` -> `raw JSON` contract and gets the exact same 5-layer
accounting validation, Pass 2 self-correction, and deterministic metrics engine.
"""

from __future__ import annotations

import json
import re
import sys
import time
from dataclasses import dataclass
from typing import Any, Protocol

import requests

GEMINI_API_BASE = "https://generativelanguage.googleapis.com/v1beta/models"
GEMINI_FALLBACK_MODELS = [
    "gemini-3.5-flash-lite",
    "gemini-3.5-flash",
    "gemini-2.5-flash-lite",
    "gemini-flash-latest",
]


@dataclass
class ExtractionRequest:
    """Canonical input passed to ANY model provider."""

    ticker: str
    prompt: str
    json_schema: dict[str, Any]
    media_parts: list[dict[str, Any]]  # [{"inlineData": {"mimeType": ..., "data": b64}}]
    selected_pages: list[int]
    total_pages: int


class ExtractionProvider(Protocol):
    """Plug-and-play contract for any extraction model."""

    name: str

    def extract(self, request: ExtractionRequest) -> tuple[dict[str, Any], str]:
        """Return `(raw_json_payload, actual_model_identifier)`."""
        ...


def parse_json_response(text: str) -> dict[str, Any]:
    """Robustly parse JSON from a model response (strips markdown fences if present)."""
    cleaned = text.strip()
    if cleaned.startswith("```"):
        cleaned = re.sub(r"^```(?:json)?\s*", "", cleaned)
        cleaned = re.sub(r"\s*```$", "", cleaned)
    return json.loads(cleaned)


class GeminiProvider:
    """Google AI Studio / Gemini API provider (supports Free Tier, zero credit card)."""

    name = "gemini"

    def __init__(
        self,
        *,
        api_key: str,
        model: str = "gemini-3.5-flash-lite",
        max_retries: int = 4,
        base_backoff_s: float = 5.0,
    ) -> None:
        self._api_key = api_key
        self._model = model
        self._max_retries = max_retries
        self._base_backoff_s = base_backoff_s

    def extract(self, request: ExtractionRequest) -> tuple[dict[str, Any], str]:
        candidates_models = [self._model] + [
            m for m in GEMINI_FALLBACK_MODELS if m != self._model
        ]
        headers = {
            "Content-Type": "application/json",
            "x-goog-api-key": self._api_key,
        }
        body = {
            "contents": [
                {
                    "role": "user",
                    "parts": [*request.media_parts, {"text": request.prompt}],
                }
            ],
            "generationConfig": {
                "temperature": 0.0,
                "responseMimeType": "application/json",
                "responseSchema": request.json_schema,
            },
        }

        last_error: Exception | None = None
        for active_model in candidates_models:
            url = f"{GEMINI_API_BASE}/{active_model}:generateContent"
            for attempt in range(1, self._max_retries + 1):
                try:
                    resp = requests.post(url, headers=headers, json=body, timeout=75)
                    if resp.status_code == 404:
                        print(
                            f"  [fallback] Model '{active_model}' unavailable (HTTP 404); trying next...",
                            file=sys.stderr,
                        )
                        last_error = RuntimeError(f"HTTP 404 for {active_model}")
                        break
                    if resp.status_code in {429, 500, 502, 503, 504}:
                        wait_s = self._base_backoff_s * (2 ** (attempt - 1))
                        print(
                            f"  [retry {attempt}/{self._max_retries}] HTTP {resp.status_code} on {active_model}, waiting {wait_s:.1f}s...",
                            file=sys.stderr,
                        )
                        time.sleep(wait_s)
                        continue
                    if resp.status_code >= 400:
                        raise RuntimeError(
                            f"Gemini API HTTP {resp.status_code}: {resp.text[:400]}"
                        )

                    data = resp.json()
                    cands = data.get("candidates") or []
                    if not cands:
                        raise RuntimeError(f"Gemini returned no candidates: {str(data)[:300]}")
                    parts = (cands[0].get("content") or {}).get("parts") or []
                    text = "".join(
                        p.get("text", "") for p in parts if isinstance(p, dict)
                    )
                    return parse_json_response(text), active_model
                except (requests.RequestException, json.JSONDecodeError) as exc:
                    last_error = exc
                    if attempt < self._max_retries:
                        time.sleep(self._base_backoff_s * attempt)
                        continue
                    raise
        raise last_error or RuntimeError("All Gemini models failed.")


class OpenAICompatibleProvider:
    """Adapter for Ollama (`http://localhost:11434/v1`), vLLM, LM Studio, Groq, OpenRouter, or OpenAI."""

    name = "openai"

    def __init__(
        self,
        *,
        base_url: str,
        model: str,
        api_key: str | None = None,
        timeout_s: int = 120,
    ) -> None:
        self._base_url = base_url.rstrip("/")
        self._model = model
        self._api_key = api_key
        self._timeout_s = timeout_s

    def extract(self, request: ExtractionRequest) -> tuple[dict[str, Any], str]:
        content: list[dict[str, Any]] = [
            {
                "type": "text",
                "text": (
                    request.prompt
                    + "\n\nReturn ONLY valid JSON matching this schema:\n"
                    + json.dumps(request.json_schema, ensure_ascii=False)
                ),
            }
        ]
        for part in request.media_parts:
            inline = part.get("inlineData") or {}
            mime = inline.get("mimeType", "image/jpeg")
            data = inline.get("data", "")
            content.append(
                {
                    "type": "image_url",
                    "image_url": {"url": f"data:{mime};base64,{data}"},
                }
            )

        headers = {"Content-Type": "application/json"}
        if self._api_key:
            headers["Authorization"] = f"Bearer {self._api_key}"

        body = {
            "model": self._model,
            "temperature": 0.0,
            "response_format": {"type": "json_object"},
            "messages": [{"role": "user", "content": content}],
        }
        resp = requests.post(
            f"{self._base_url}/chat/completions",
            headers=headers,
            json=body,
            timeout=self._timeout_s,
        )
        if resp.status_code >= 400:
            raise RuntimeError(
                f"OpenAI-compatible API HTTP {resp.status_code}: {resp.text[:400]}"
            )
        data = resp.json()
        text = data["choices"][0]["message"]["content"]
        return parse_json_response(text), self._model


class CustomHttpProvider:
    """Adapter for your own custom FastAPI / PyTorch / HuggingFace extraction service.

    POSTs standardized JSON:
      {
        "ticker": "TMGH",
        "prompt": "...",
        "schema": { ... },
        "selectedPages": [1, 2, 9, ...],
        "totalPages": 64,
        "pages": [{ "mimeType": "image/jpeg", "dataBase64": "..." }]
      }
    Expects back a JSON object matching `schema.py` directly.
    """

    name = "http"

    def __init__(
        self,
        *,
        endpoint_url: str,
        model_label: str = "custom-model",
        api_key: str | None = None,
        timeout_s: int = 180,
    ) -> None:
        self._endpoint_url = endpoint_url
        self._model_label = model_label
        self._api_key = api_key
        self._timeout_s = timeout_s

    def extract(self, request: ExtractionRequest) -> tuple[dict[str, Any], str]:
        headers = {"Content-Type": "application/json"}
        if self._api_key:
            headers["Authorization"] = f"Bearer {self._api_key}"

        payload = {
            "ticker": request.ticker,
            "prompt": request.prompt,
            "schema": request.json_schema,
            "selectedPages": request.selected_pages,
            "totalPages": request.total_pages,
            "pages": [
                {
                    "mimeType": (p.get("inlineData") or {}).get("mimeType"),
                    "dataBase64": (p.get("inlineData") or {}).get("data"),
                }
                for p in request.media_parts
            ],
        }
        resp = requests.post(
            self._endpoint_url,
            headers=headers,
            json=payload,
            timeout=self._timeout_s,
        )
        if resp.status_code >= 400:
            raise RuntimeError(
                f"Custom model HTTP {resp.status_code}: {resp.text[:400]}"
            )
        return resp.json(), self._model_label
