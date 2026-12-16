export type { EntityFilterOption, FundEntitySelection } from './fund-display/entity-metadata';
export { resolveFundShortName, resolveFundLogo, resolveFundBankIds, resolveFundBankLabel, matchesBankFilter, isDroppedStartaDuplicate, getBankFilterOptions, getManagerFilterOptions, matchesEntityFilter, resolveFundReturn, resolveFundYtdReturn } from './fund-display/entity-metadata';
export type { FundTypeId, FundTypeStat } from './fund-display/type-classifier';
export { classifyFundType, buildFundTypeStats, matchesFundTypes, getFundTypeLabel } from './fund-display/type-classifier';
export type { FundCategoryNodeId, FundCategoryTreeNode } from './fund-display/category-tree';
export { getFundCategoryLabel, classifyFundCategoryPath, buildFundCategoryTree, matchesFundCategoryIds } from './fund-display/category-tree';
export type { SimilarFundCandidate } from './fund-display/similar-funds';
export { selectSimilarFunds } from './fund-display/similar-funds';
