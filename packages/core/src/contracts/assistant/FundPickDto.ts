export interface FundPickDto {
  code: string;
  name: string;
  logo?: string;
  /** This year so far. */
  returnYtd?: number;
}
