'use client';

import React, { useMemo, useState } from 'react';
import type { ChartDto } from '@meezan/core/contracts/market/ChartDto';
import type { ChartRange } from '@meezan/core/contracts/market/ChartRange';
import { Num } from '@/components/ui/Num';
import { Spinner } from '@/components/ui/Spinner';
import {
  formatChartRangeLabel,
  formatPrice,
  formatSignedPct,
} from '../lib/formatMarketNumber';

export interface PriceChartSvgProps {
  chart: ChartDto | null;
  loading: boolean;
  ranges: ChartRange[];
  selectedRange: ChartRange;
  onSelectRange: (range: ChartRange) => void;
  unitLabel?: string;
}

const WIDTH = 720;
const HEIGHT = 260;
const PAD_X = 16;
const PAD_Y = 22;

export function PriceChartSvg({
  chart,
  loading,
  ranges,
  selectedRange,
  onSelectRange,
  unitLabel = 'ج.م',
}: PriceChartSvgProps) {
  const [hoverIdx, setHoverIdx] = useState<number | null>(null);

  const geometry = useMemo(() => {
    if (!chart || chart.v.length < 2) return null;
    const values = chart.v;
    const minVal = Math.min(...values);
    const maxVal = Math.max(...values);
    const span = maxVal - minVal || 1;
    const plotW = WIDTH - PAD_X * 2;
    const plotH = HEIGHT - PAD_Y * 2;

    const coords = values.map((v, i) => {
      const x = PAD_X + (i / (values.length - 1)) * plotW;
      const y = PAD_Y + (1 - (v - minVal) / span) * plotH;
      return { x, y, v, t: chart.t[i] ?? '' };
    });

    const linePath = coords
      .map((pt, i) => `${i === 0 ? 'M' : 'L'}${pt.x.toFixed(1)},${pt.y.toFixed(1)}`)
      .join(' ');
    const areaPath = `${linePath} L${coords[coords.length - 1].x.toFixed(1)},${(
      HEIGHT - PAD_Y
    ).toFixed(1)} L${coords[0].x.toFixed(1)},${(HEIGHT - PAD_Y).toFixed(1)} Z`;

    const isPositive = chart.changePct >= 0;
    return { coords, linePath, areaPath, isPositive };
  }, [chart]);

  const activePoint =
    geometry && hoverIdx !== null ? geometry.coords[hoverIdx] ?? null : null;

  const handlePointer = (e: React.MouseEvent<SVGSVGElement>) => {
    if (!geometry) return;
    const rect = e.currentTarget.getBoundingClientRect();
    const relX = (e.clientX - rect.left) / rect.width;
    const idx = Math.round(relX * (geometry.coords.length - 1));
    setHoverIdx(Math.max(0, Math.min(geometry.coords.length - 1, idx)));
  };

  const strokeColor = geometry?.isPositive === false ? '#FF5B47' : '#10B981';

  return (
    <div className="rounded-[28px] border border-[#C4D3CB]/80 bg-white p-5 sm:p-6">
      <div className="mb-4 flex flex-wrap items-center justify-between gap-3">
        <div className="min-h-[28px] text-[15px] font-medium text-[#06150F]">
          {activePoint ? (
            <span className="inline-flex flex-wrap items-center gap-2">
              <Num className="font-heading text-[18px] font-semibold">
                {formatPrice(activePoint.v)} {unitLabel}
              </Num>
              <span className="text-[#06150F]/65">
                <Num>{activePoint.t}</Num>
              </span>
            </span>
          ) : chart ? (
            <span className="inline-flex flex-wrap items-center gap-3 text-[14px] text-[#06150F]/70">
              <span>
                تغير الفترة:{' '}
                <Num
                  className={`font-semibold ${
                    chart.changePct >= 0 ? 'text-[#0A6B4C]' : 'text-[#B42318]'
                  }`}
                >
                  {formatSignedPct(chart.changePct)}
                </Num>
              </span>
              <span>
                أدنى: <Num className="font-semibold text-[#06150F]">{formatPrice(chart.low)}</Num>
              </span>
              <span>
                أعلى: <Num className="font-semibold text-[#06150F]">{formatPrice(chart.high)}</Num>
              </span>
            </span>
          ) : (
            <span className="text-[14px] text-[#06150F]/60">حركة السعر</span>
          )}
        </div>

        <div className="flex flex-wrap items-center gap-1.5" role="group" aria-label="الفترة الزمنية">
          {ranges.map((r) => {
            const active = r === selectedRange;
            return (
              <button
                key={r}
                type="button"
                onClick={() => {
                  setHoverIdx(null);
                  onSelectRange(r);
                }}
                aria-pressed={active}
                className={`min-h-[38px] rounded-full px-3.5 text-[13px] font-semibold transition-colors ${
                  active
                    ? 'bg-[#06281E] text-white'
                    : 'bg-[#EFF5F1] text-[#06150F]/80 hover:bg-[#E2ECE6]'
                }`}
              >
                {formatChartRangeLabel(r)}
              </button>
            );
          })}
        </div>
      </div>

      {loading ? (
        <div className="flex h-[240px] items-center justify-center gap-3 rounded-[20px] bg-[#EFF5F1]/60">
          <Spinner size={24} />
          <span className="text-[15px] text-[#06150F]/65">جاري تحميل الرسم البياني...</span>
        </div>
      ) : !geometry ? (
        <div className="flex h-[200px] items-center justify-center rounded-[20px] bg-[#EFF5F1]/60 px-4 text-center text-[15px] text-[#06150F]/65">
          لا توجد بيانات تاريخية كافية لهذه الفترة حالياً.
        </div>
      ) : (
        <div className="relative" dir="ltr">
          <svg
            viewBox={`0 0 ${WIDTH} ${HEIGHT}`}
            className="h-[230px] w-full select-none sm:h-[260px]"
            onMouseMove={handlePointer}
            onMouseLeave={() => setHoverIdx(null)}
            role="img"
            aria-label="رسم بياني لحركة السعر"
          >
            <defs>
              <linearGradient id="meezanChartFill" x1="0" y1="0" x2="0" y2="1">
                <stop offset="0%" stopColor={strokeColor} stopOpacity="0.22" />
                <stop offset="100%" stopColor={strokeColor} stopOpacity="0.01" />
              </linearGradient>
            </defs>

            <path d={geometry.areaPath} fill="url(#meezanChartFill)" />
            <path
              d={geometry.linePath}
              fill="none"
              stroke={strokeColor}
              strokeWidth="2.75"
              strokeLinecap="round"
              strokeLinejoin="round"
            />

            {chart?.events?.map((ev, idx) => {
              const pt = geometry.coords.find((c) => c.t === ev.t);
              if (!pt) return null;
              return (
                <circle
                  key={`${ev.t}-${idx}`}
                  cx={pt.x}
                  cy={HEIGHT - 10}
                  r="4"
                  fill="#06281E"
                  opacity="0.7"
                >
                  <title>
                    {ev.kind === 'dividend'
                      ? `توزيع نقدي: ${ev.amount ?? ''} ج.م (${ev.t})`
                      : `تجزئة / أسهم مجانية (${ev.t})`}
                  </title>
                </circle>
              );
            })}

            {activePoint && (
              <>
                <line
                  x1={activePoint.x}
                  y1={PAD_Y}
                  x2={activePoint.x}
                  y2={HEIGHT - PAD_Y}
                  stroke="#06281E"
                  strokeOpacity="0.25"
                  strokeDasharray="4 4"
                />
                <circle
                  cx={activePoint.x}
                  cy={activePoint.y}
                  r="5.5"
                  fill={strokeColor}
                  stroke="#FFFFFF"
                  strokeWidth="2.5"
                />
              </>
            )}
          </svg>
        </div>
      )}
    </div>
  );
}
