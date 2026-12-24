/** What usually comes in a month, for the plan. It is never shown as money in hand. */
export interface MoneySetupBody {
  usualIncome?: number;
  /** Rent, food, bills, transport, without instalments. */
  essentials?: number;
  /** The user kept their number after seeing what is really spent. */
  keepEssentials?: boolean;
}
