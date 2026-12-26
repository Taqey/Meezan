'use client';

import React, { useState } from 'react';
import { AppPromoBanner } from '@/components/ui/AppPromoBanner';
import { SiteFooter } from '@/components/ui/SiteFooter';
import { SiteHeader } from '@/components/ui/SiteHeader';
import { useFundsList } from '../hooks/useFundsList';
import { useMarketSearch } from '../hooks/useMarketSearch';
import { useMarketsOverview } from '../hooks/useMarketsOverview';
import { useStocksList } from '../hooks/useStocksList';
import { FundsTabPanel } from './FundsTabPanel';
import { GoldTabPanel } from './GoldTabPanel';
import { IndicesStrip } from './IndicesStrip';
import { IndicesTabPanel } from './IndicesTabPanel';
import { MarketSearchBar } from './MarketSearchBar';
import { StocksTabPanel } from './StocksTabPanel';

export type MarketTab = 'stocks' | 'funds' | 'indices' | 'gold';

const TABS: { id: MarketTab; label: string }[] = [
  { id: 'stocks', label: 'الأسهم' },
  { id: 'funds', label: 'الصناديق' },
  { id: 'indices', label: 'المؤشرات' },
  { id: 'gold', label: 'الدهب' },
];

export function MarketsHubView() {
  const [activeTab, setActiveTab] = useState<MarketTab>('stocks');
  const overview = useMarketsOverview();
  const stocks = useStocksList();
  const funds = useFundsList();
  const search = useMarketSearch();

  return (
    <div className="min-h-screen bg-white text-[#06150F]">
      <SiteHeader active="markets" />

      <main className="pb-16">
        <section className="border-b border-[#C4D3CB]/60 bg-white pb-8 pt-6 sm:pb-10 sm:pt-10">
          <div className="meezan-wrap space-y-6">
            <div className="max-w-2xl space-y-3">
              <p className="font-heading text-[14px] font-semibold text-[#0A6B4C]">
                الأسواق المصرية · بيانات مباشرة
              </p>
              <h1 className="font-heading text-[36px] font-semibold leading-tight text-[#06150F] sm:text-[52px]">
                السوق المصري بالأرقام.
              </h1>
              <p className="text-[17px] leading-relaxed text-[#06150F]/75 sm:text-[19px]">
                أسهم البورصة المصرية، الفرز الشرعي بمصادره، القيمة العادلة، صناديق الاستثمار،
                وأسعار الذهب — في مكان واحد واضح وبدون توصيات شراء أو بيع.
              </p>
            </div>

            <IndicesStrip
              indices={overview.indices}
              gold={overview.gold}
              loading={overview.loading}
              onSelectIndices={() => setActiveTab('indices')}
              onSelectGold={() => setActiveTab('gold')}
            />
          </div>
        </section>

        <section className="pt-8">
          <div className="meezan-wrap space-y-6">
            <MarketSearchBar search={search} />

            <div
              role="tablist"
              aria-label="أقسام السوق المصري"
              className="flex gap-2 overflow-x-auto pb-1"
            >
              {TABS.map((tab) => {
                const selected = activeTab === tab.id;
                return (
                  <button
                    key={tab.id}
                    type="button"
                    role="tab"
                    aria-selected={selected}
                    onClick={() => setActiveTab(tab.id)}
                    className={`min-h-[46px] shrink-0 rounded-full px-6 font-heading text-[16px] font-semibold transition-colors ${
                      selected
                        ? 'bg-[#06281E] text-white'
                        : 'bg-[#EFF5F1] text-[#06150F] hover:bg-[#E2ECE6]'
                    }`}
                  >
                    {tab.label}
                  </button>
                );
              })}
            </div>

            <div role="tabpanel">
              {activeTab === 'stocks' && <StocksTabPanel state={stocks} />}
              {activeTab === 'funds' && <FundsTabPanel state={funds} />}
              {activeTab === 'indices' && (
                <IndicesTabPanel
                  indices={overview.indices}
                  loading={overview.loading}
                  error={overview.error}
                  retry={overview.retry}
                />
              )}
              {activeTab === 'gold' && (
                <GoldTabPanel gold={overview.gold} loading={overview.loading} />
              )}
            </div>

            <div className="pt-6">
              <AppPromoBanner
                title="عايز تنبيهات القيمة العادلة ومبسّط المحفظة؟ ده في الأبلكيشن"
                subtitle="تابع أسهمك وصناديقك المفضلة، استلم تنبيه لما السعر ينزل تحت القيمة العادلة أو يتغير الحكم الشرعي، وابني خطتك المالية كاملة على موبايلك."
              />
            </div>
          </div>
        </section>
      </main>

      <SiteFooter />
    </div>
  );
}
