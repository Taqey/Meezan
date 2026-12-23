import type { RiskBand } from '../contracts/assistant/RiskBand';

export interface AssistantPathInput {
  setupDone: boolean;
  usualSurplus: number;
  saved: number;
  target: number;
  commitments: number;
  monthlyReserve: number;
  topDebtRate: number;
  answered: number;
  totalQuestions: number;
  band?: RiskBand;
}
