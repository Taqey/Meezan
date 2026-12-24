/** Tools grouped by the question people ask, not by what the tool is called. */
export const toolGroups = [
  { key: 'buy', tools: ['inst', 'buy', 'rent', 'finish', 'carcost', 'wedding'] },
  { key: 'borrow', tools: ['loan', 'debt', 'card', 'certloan'] },
  { key: 'save', tools: ['goal', 'gam', 'cert', 'goldcert', 'tbill', 'fx', 'edu', 'season', 'inf', 'free'] },
  { key: 'work', tools: ['salary', 'carwork', 'biz', 'runway', 'abroad'] },
  { key: 'duty', tools: ['zak'] },
] as const;

export type ToolKey = (typeof toolGroups)[number]['tools'][number];

/** Everything after the first eleven; their fields and results live in files of their own. */
export type MoreToolKey = Exclude<ToolKey, 'inst' | 'loan' | 'buy' | 'debt' | 'cert' | 'rent' | 'goal' | 'gam' | 'inf' | 'zak' | 'free'>;
