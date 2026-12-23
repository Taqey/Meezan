export interface EmergencyDto {
  saved: number;
  target: number;
  months: number;
  monthlyNeed: number;
  suggestedTransfer: number;
  monthsToFinish?: number;
  movedThisMonth: boolean;
}
