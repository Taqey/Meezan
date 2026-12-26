'use client';

import { useEffect, useState } from 'react';
import type { IndexRowDto } from '@meezan/core/contracts/market/IndexRowDto';
import { getLandingIndices } from '../api/getLandingIndices';

export interface LandingIndexItem {
  code: string;
  label: string;
  value: number;
  changePct: number;
}

const FALLBACK_INDICES: LandingIndexItem[] = [
  { code: 'EGX30', label: 'EGX 30', value: 50609.3, changePct: 0.39 },
  { code: 'EGX33', label: 'EGX 33', value: 6035.06, changePct: 0.13 },
  { code: 'EGX70', label: 'EGX 70', value: 16503.0, changePct: 1.23 },
];

const TARGET_ORDER: Array<{ key: string; label: string }> = [
  { key: 'EGX30', label: 'EGX 30' },
  { key: 'EGX33', label: 'EGX 33' },
  { key: 'EGX70', label: 'EGX 70' },
];

function normalizeCode(raw: string): string {
  return raw.toUpperCase().replace(/[^A-Z0-9]/g, '');
}

function matchIndex(rows: IndexRowDto[], targetKey: string): IndexRowDto | undefined {
  return rows.find((row) => {
    const code = normalizeCode(row.code);
    const name = normalizeCode(row.name);
    if (targetKey === 'EGX30') {
      return (
        code === 'EGX30' ||
        (name.startsWith('EGX30') && !name.includes('TR') && !name.includes('CAPPED'))
      );
    }
    if (targetKey === 'EGX33') {
      return code.startsWith('EGX33') || name.startsWith('EGX33');
    }
    if (targetKey === 'EGX70') {
      return code.startsWith('EGX70') || name.startsWith('EGX70');
    }
    return code === targetKey;
  });
}

export function useLandingIndices() {
  const [indices, setIndices] = useState<LandingIndexItem[]>(FALLBACK_INDICES);
  const [isLive, setIsLive] = useState(false);

  useEffect(() => {
    let active = true;

    getLandingIndices()
      .then((rows) => {
        if (!active || !Array.isArray(rows) || rows.length === 0) return;

        let matchedAny = false;
        const resolved = TARGET_ORDER.map((target, idx) => {
          const hit = matchIndex(rows, target.key);
          if (hit && typeof hit.value === 'number') {
            matchedAny = true;
            return {
              code: target.key,
              label: target.label,
              value: hit.value,
              changePct: typeof hit.changePct === 'number' ? hit.changePct : 0,
            };
          }
          return FALLBACK_INDICES[idx];
        });

        if (matchedAny) {
          setIndices(resolved);
          setIsLive(true);
        }
      })
      .catch(() => {
        // Keep clean fallback values when API is unreachable
      });

    return () => {
      active = false;
    };
  }, []);

  return { indices, isLive };
}
