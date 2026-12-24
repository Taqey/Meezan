import type { AssessmentDto } from '@meezan/core/contracts/assistant/AssessmentDto';
import type { AssistantDto } from '@meezan/core/contracts/assistant/AssistantDto';
import type { Bucket } from '@meezan/core/contracts/assistant/Bucket';
import type { EmergencyDto } from '@meezan/core/contracts/assistant/EmergencyDto';
import type { FundPickDto } from '@meezan/core/contracts/assistant/FundPickDto';
import type { GapDto } from '@meezan/core/contracts/assistant/GapDto';
import type { HealthDto } from '@meezan/core/contracts/assistant/HealthDto';
import type { InvestmentPlanDto } from '@meezan/core/contracts/assistant/InvestmentPlanDto';
import type { PlanAmountsBody } from '@meezan/core/contracts/assistant/PlanAmountsBody';
import type { PurchaseBody } from '@meezan/core/contracts/assistant/PurchaseBody';
import type { MoneyWriteResultDto } from '@meezan/core/contracts/money/MoneyWriteResultDto';
import { api } from '@/lib/apiClient';

export const assistantApi = {
  overview: (signal?: AbortSignal) => api.get<AssistantDto>('/assistant', { signal }),
  emergency: (signal?: AbortSignal) => api.get<EmergencyDto>('/assistant/emergency', { signal }),
  gap: (signal?: AbortSignal) => api.get<GapDto>('/assistant/gap', { signal }),
  health: (signal?: AbortSignal) => api.get<HealthDto>('/assistant/health', { signal }),
  assessment: (signal?: AbortSignal) => api.get<AssessmentDto>('/assistant/assessment', { signal }),
  answer: (answers: AssessmentDto['answers']) => api.put<AssessmentDto>('/assistant/assessment', { answers }),
  plan: (signal?: AbortSignal) => api.get<InvestmentPlanDto>('/assistant/plan', { signal }),
  setAmounts: (body: PlanAmountsBody) => api.put<InvestmentPlanDto>('/assistant/plan', body),
  funds: (bucket: Bucket, signal?: AbortSignal) => api.get<FundPickDto[]>(`/assistant/funds/${bucket}`, { signal }),
  purchase: (body: PurchaseBody) => api.post<{ id: number }>('/assistant/purchases', body),
  moveToEmergency: (amount: number) => api.post<MoneyWriteResultDto>('/money/savings/transfer', { amount }),
};
