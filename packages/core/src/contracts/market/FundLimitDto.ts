/** What the prospectus lets a fund hold of one kind, as a share of its assets. */
export interface FundLimitDto {
  name: string;
  /** 0 when there is no least share. */
  min: number;
  /** 100 when there is no largest share. */
  max: number;
  /** Cash and debt: what the fund moves to when the market is rough. */
  isDefensive: boolean;
  note?: string;
}
