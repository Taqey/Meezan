import type { RiskBand } from '../contracts/assistant/RiskBand';

export interface AssistantPathInput {
  setupDone: boolean;
  usualSurplus: number;
  saved: number;
  target: number;
  commitments: number;
  monthlyReserve: number;
  /** Everything of this month is paid or set aside. */
  commitmentsDone: boolean;
  /** This month's emergency part moved. */
  emergencyDone: boolean;
  topDebtRate: number;
  answered: number;
  totalQuestions: number;
  band?: RiskBand;
}
