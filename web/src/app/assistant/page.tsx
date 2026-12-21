'use client';

import React, { useEffect, useState } from 'react';
import { AnimatePresence, motion } from 'framer-motion';
import { useAuth } from '@/context/AuthContext';
import { PageTransition } from '@/components/motion/MeezanMotion';
import { apiFetch } from '@/lib/api';
import { type BucketKey } from '@/lib/finance-engine';
import type {
  DashTab,
  MetricKey,
  PortfolioHolding,
  RecommendedItem,
} from '@/components/assistant/types';
import { AssistantWizard } from '@/components/assistant/AssistantWizard';
import { AssistantStoryTour } from '@/components/assistant/AssistantStoryTour';
import { AssistantTopNav } from '@/components/assistant/AssistantTopNav';
import { GuestSaveBanner } from '@/components/assistant/GuestSaveBanner';
import { PersonalityHeroCard } from '@/components/assistant/PersonalityHeroCard';
import { SafetyHealthSection } from '@/components/assistant/SafetyHealthSection';
import { AllocationStorySection } from '@/components/assistant/AllocationStorySection';
import { ProInvestorGuideSection } from '@/components/assistant/ProInvestorGuideSection';
import { RecommendedFundsSection } from '@/components/assistant/RecommendedFundsSection';
import { ExpensesTrackerTab } from '@/components/assistant/ExpensesTrackerTab';
import { HoldingsRebalanceTab } from '@/components/assistant/HoldingsRebalanceTab';
import { CalculatorsHubTab } from '@/components/assistant/CalculatorsHubTab';
import { MetricExplainModal } from '@/components/assistant/MetricExplainModal';
import { FundAlternativesModal } from '@/components/assistant/FundAlternativesModal';
import { useAssistantProfile } from '@/hooks/assistant/useAssistantProfile';
import { useAssistantCalculators } from '@/hooks/assistant/useAssistantCalculators';
import { useAssistantRecommendations } from '@/hooks/assistant/useAssistantRecommendations';

export default function AssistantPage() {
  const { user } = useAuth();
  const [dashTab, setDashTab] = useState<DashTab>('plan');
  const [activeExplainKey, setActiveExplainKey] = useState<MetricKey | null>(null);
  const [altsModalRec, setAltsModalRec] = useState<RecommendedItem | null>(null);
  const [newAssetBucket, setNewAssetBucket] = useState<BucketKey>('core');
  const [newAssetName, setNewAssetName] = useState('');
  const [newAssetValue, setNewAssetValue] = useState(50000);

  const profile = useAssistantProfile(user);
  const calcs = useAssistantCalculators(profile.input, profile.holdings);
  const recs = useAssistantRecommendations(
    profile.hasCompleted,
    profile.input.experienceMode,
    profile.input.halalOnly,
    calcs.bucketKeysParam
  );

  useEffect(() => {
    if (!altsModalRec) return;
    const onKeyDown = (e: KeyboardEvent) => {
      if (e.key === 'Escape') setAltsModalRec(null);
    };
    window.addEventListener('keydown', onKeyDown);
    return () => window.removeEventListener('keydown', onKeyDown);
  }, [altsModalRec]);

  const completeWizard = async () => {
    profile.clearAutoAdvance();
    await profile.persistProfile(profile.input);
    profile.setHasCompleted(true);
    profile.setShowStoryTour(true);
    setDashTab('plan');
  };

  const addHolding = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!user || !newAssetName.trim() || newAssetValue < 0) return;
    try {
      const created = await apiFetch<PortfolioHolding>('/api/me/holdings', {
        method: 'POST',
        auth: true,
        body: JSON.stringify({
          bucket: newAssetBucket,
          assetName: newAssetName.trim(),
          currentValueEgp: Number(newAssetValue),
        }),
      });
      profile.setHoldings((prev) => [created, ...prev]);
      setNewAssetName('');
    } catch {
      // ignore
    }
  };

  const deleteHolding = async (id: number) => {
    if (!user) return;
    try {
      await apiFetch(`/api/me/holdings/${id}`, { method: 'DELETE', auth: true });
      profile.setHoldings((prev) => prev.filter((h) => h.id !== id));
    } catch {
      // ignore
    }
  };

  if (profile.hydrating) {
    return (
      <div className="min-h-screen grid place-items-center bg-[var(--bg)]">
        <p className="text-[15px] font-semibold text-[var(--ink-muted)]">جاري تجهيز مساعدك الاقتصادي...</p>
      </div>
    );
  }

  return (
    <PageTransition className="min-h-screen bg-[var(--bg)] flex flex-col min-w-0">
      {!profile.hasCompleted ? (
        <AssistantWizard
          input={profile.input}
          onChangeInput={profile.setInput}
          activeQuestions={profile.activeQuestions}
          safeStep={profile.safeStep}
          essentialPresets={profile.essentialPresets}
          onPrev={() => {
            profile.clearAutoAdvance();
            profile.setStep((s) => Math.max(0, s - 1));
          }}
          onNext={() => {
            profile.clearAutoAdvance();
            profile.setStep((s) => Math.min(profile.activeQuestions.length - 1, s + 1));
          }}
          onAdvanceWithDelay={profile.advanceWithDelay}
          onComplete={completeWizard}
        />
      ) : profile.showStoryTour ? (
        <AssistantStoryTour
          input={profile.input}
          plan={calcs.plan}
          recommendations={recs.recommendations}
          onExplain={setActiveExplainKey}
          onFinish={() => profile.setShowStoryTour(false)}
        />
      ) : (
        <div className="flex-1 flex flex-col min-w-0">
          <AssistantTopNav
            dashTab={dashTab}
            investorTypeAr={calcs.plan.investorTypeAr}
            sScore={calcs.plan.sScore}
            onSelectTab={setDashTab}
            onOpenTour={() => profile.setShowStoryTour(true)}
            onResetWizard={() => {
              profile.setHasCompleted(false);
              profile.setShowStoryTour(false);
              profile.setStep(0);
            }}
          />

          <div className="flex-1 min-w-0 p-4 sm:p-6 lg:p-8 max-w-[1160px] w-full mx-auto pb-24 lg:pb-10 flex flex-col gap-5">
            {!user && <GuestSaveBanner />}

            <AnimatePresence mode="wait">
            {dashTab === 'plan' && (
              <motion.div
                key="dash-plan"
                initial={{ opacity: 0, y: 12 }}
                animate={{ opacity: 1, y: 0 }}
                exit={{ opacity: 0, y: -8 }}
                transition={{ duration: 0.24, ease: [0.22, 1, 0.36, 1] }}
                className="flex flex-col gap-5"
              >
                <PersonalityHeroCard input={profile.input} plan={calcs.plan} onExplain={setActiveExplainKey} />
                <SafetyHealthSection plan={calcs.plan} onExplain={setActiveExplainKey} />
                <AllocationStorySection
                  input={profile.input}
                  plan={calcs.plan}
                  inflationPct={calcs.effectiveInflation}
                  onToggleSimplified={(simplified) =>
                    profile.setInput({ ...profile.input, simplifiedBalancedMode: simplified })
                  }
                  onExplain={setActiveExplainKey}
                />
                {profile.input.experienceMode === 'self_directed' && (
                  <ProInvestorGuideSection input={profile.input} plan={calcs.plan} />
                )}
                <RecommendedFundsSection
                  input={profile.input}
                  plan={calcs.plan}
                  recommendations={recs.recommendations}
                  recsLoading={recs.recsLoading}
                  recsError={recs.recsError}
                  onRetry={recs.retryRecommendations}
                  onOpenAlternatives={setAltsModalRec}
                  onExplain={setActiveExplainKey}
                />
              </motion.div>
            )}

            {dashTab === 'expenses' && (
              <motion.div
                key="dash-expenses"
                initial={{ opacity: 0, y: 12 }}
                animate={{ opacity: 1, y: 0 }}
                exit={{ opacity: 0, y: -8 }}
                transition={{ duration: 0.24, ease: [0.22, 1, 0.36, 1] }}
              >
              <ExpensesTrackerTab
                estimatedEssentialsEgp={profile.input.monthlyEssentials}
                estimatedWantsEgp={profile.input.monthlyWants}
                onSyncActualBudget={(essentialsEgp, wantsEgp) => {
                  const next = {
                    ...profile.input,
                    monthlyEssentials: essentialsEgp,
                    monthlyWants: wantsEgp,
                  };
                  profile.setInput(next);
                  void profile.persistProfile(next);
                }}
              />
              </motion.div>
            )}

            {dashTab === 'holdings' && (
              <motion.div
                key="dash-holdings"
                initial={{ opacity: 0, y: 12 }}
                animate={{ opacity: 1, y: 0 }}
                exit={{ opacity: 0, y: -8 }}
                transition={{ duration: 0.24, ease: [0.22, 1, 0.36, 1] }}
              >
              <HoldingsRebalanceTab
                isAuthenticated={Boolean(user)}
                holdings={profile.holdings}
                newAssetBucket={newAssetBucket}
                newAssetName={newAssetName}
                newAssetValue={newAssetValue}
                rebalance={calcs.rebalance}
                onChangeBucket={setNewAssetBucket}
                onChangeName={setNewAssetName}
                onChangeValue={setNewAssetValue}
                onAddHolding={addHolding}
                onDeleteHolding={deleteHolding}
              />
              </motion.div>
            )}

            {dashTab === 'calculators' && (
              <motion.div
                key="dash-calculators"
                initial={{ opacity: 0, y: 12 }}
                animate={{ opacity: 1, y: 0 }}
                exit={{ opacity: 0, y: -8 }}
                transition={{ duration: 0.24, ease: [0.22, 1, 0.36, 1] }}
              >
              <CalculatorsHubTab
                fin={calcs.fin}
                finResult={calcs.finResult}
                onChangeFin={calcs.setFin}
                re={calcs.re}
                reResult={calcs.reResult}
                onChangeRe={calcs.setRe}
                inf={calcs.inf}
                infResult={calcs.infResult}
                onChangeInf={calcs.setInf}
                goal={calcs.goal}
                goalResult={calcs.goalResult}
                onChangeGoal={calcs.setGoal}
                platformInflationPct={calcs.platformInflationPct}
              />
              </motion.div>
            )}
            </AnimatePresence>
          </div>
        </div>
      )}

      <MetricExplainModal
        explanation={activeExplainKey ? calcs.explanations[activeExplainKey] : null}
        onClose={() => setActiveExplainKey(null)}
      />

      <FundAlternativesModal
        rec={altsModalRec}
        bucketLabel={
          altsModalRec
            ? (calcs.plan.buckets.find((b) => b.key === altsModalRec.bucket)?.labelAr ?? String(altsModalRec.bucket))
            : ''
        }
        onClose={() => setAltsModalRec(null)}
      />
    </PageTransition>
  );
}
