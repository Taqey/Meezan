export type { FundRangeKey, FundPricePoint, FundAllocationItem, AllocationScenarioSlice, AllocationScenarios, ProspectusLink, ParsedFundDescription } from './fund-description/types';
export { parseFundDescription } from './fund-description/description-parser';
export { computeAllocationScenarios } from './fund-description/allocation-scenarios';
export { filterPriceHistoryByRange } from './fund-description/price-history-filter';
export type { StartaFundSnapshot, StartaMatcher } from './fund-description/starta-matcher';
export { matchStartaFundLinear, createStartaMatcher, matchStartaFund, inferStartaFundMeta, getUnmatchedStartaFunds } from './fund-description/starta-matcher';
