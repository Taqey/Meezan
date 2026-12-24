export interface PurificationBody {
  ticker: string;
  method: 'musaffa' | 'sp' | 'aaoifi';
  shares?: number;
  dividends?: number;
  capitalGain?: number;
  daysHeld?: number;
}
