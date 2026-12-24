export interface ToolResult {
  title: string;
  /** The big number, or an answer in words instead. */
  value?: number;
  suffix?: string;
  answer?: string;
  unit?: string;
  note?: string;
  /** Something that costs the user. */
  bad?: boolean;
  facts: [title: string, value: string][];
}
