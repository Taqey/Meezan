'use client';

import { useEffect, useState } from 'react';
import { formatApiError } from '@meezan/core/api/formatApiError';
import { evaluateAssistantPlan } from '@meezan/core/engines/evaluateAssistantPlan';
import type { AssistantAssessmentInput } from '@meezan/core/types/AssistantAssessmentInput';
import type { FundRecommendationDto } from '@meezan/core/types/FundRecommendationDto';
import { recommendFunds } from '../api/recommendFunds';

const DEFAULT_INPUT: AssistantAssessmentInput = {
  monthlyNetIncomeEgp: 40000,
  essentialExpensesEgp: 14000,
  variableExpensesEgp: 4000,
  monthlyInstallmentsEgp: 6000,
  highInterestDebtEgp: 0,
  highInterestAprPercent: 0,
  emergencyCashEgp: 75000,
  age: 32,
  incomeStability: 'stable',
  supportsFamily: true,
  soleBreadwinner: false,
  behavioralScores: [5, 5, 5, 5, 10, 5, 5],
  liquidityNeed: 'no',
  horizon: 'gt5',
  goldPreference: 'standard',
  halalOnly: true,
  guidanceMode: 'hands_off',
};

export function useAssistantFlow() {
  const [step, setStep] = useState<'1' | '2' | '3' | '4' | '5'>('5');
  const [input, setInput] = useState<AssistantAssessmentInput>(DEFAULT_INPUT);
  const [recommendations, setRecommendations] = useState<FundRecommendationDto[]>([]);
  const [recsLoading, setRecsLoading] = useState(false);
  const [recsError, setRecsError] = useState<string | null>(null);

  const plan = evaluateAssistantPlan(input);
  const bucketKeys = plan.allocations.map((a) => a.key).join(',');

  useEffect(() => {
    if (step !== '5' || input.guidanceMode !== 'hands_off' || plan.allocations.length === 0) {
      return;
    }
    let active = true;
    setRecsLoading(true);
    setRecsError(null);

    recommendFunds({
      buckets: plan.allocations.map((a) => a.key),
      halalOnly: input.halalOnly,
    })
      .then((res) => {
        if (active) setRecommendations(res.items);
      })
      .catch((err) => {
        if (active) setRecsError(formatApiError(err, 'Failed to load fund recommendations', true));
      })
      .finally(() => {
        if (active) setRecsLoading(false);
      });

    return () => {
      active = false;
    };
  }, [step, input.guidanceMode, input.halalOnly, bucketKeys, plan.allocations]);

  function updateField<K extends keyof AssistantAssessmentInput>(
    key: K,
    value: AssistantAssessmentInput[K]
  ) {
    setInput((prev) => ({ ...prev, [key]: value }));
  }

  function updateBehavioralScore(index: number, score: number) {
    setInput((prev) => ({
      ...prev,
      behavioralScores: prev.behavioralScores.map((s, i) => (i === index ? score : s)),
    }));
  }

  return {
    step,
    setStep,
    input,
    updateField,
    updateBehavioralScore,
    plan,
    recommendations,
    recsLoading,
    recsError,
  };
}
