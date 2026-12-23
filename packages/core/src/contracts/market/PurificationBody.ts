export interface PurificationBody {
  ticker: string;
  method: 'musaffa' | 'sp' | 'aaoifi' | 'faisal';
  shares?: number;
  dividends?: number;
  capitalGain?: number;
  daysHeld?: number;
}
