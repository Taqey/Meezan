export interface ToolResult {
  title: string;
  /** The big number, or an answer in words instead. */
  value?: number;
  suffix?: string;
  answer?: string;
  unit?: string;
  note?: string;
  /** A line to measure against, neither good nor bad news. */
  plain?: boolean;
  /** Something that costs the user. */
  bad?: boolean;
  facts: [title: string, value: string][];
}
