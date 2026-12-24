/** Tools grouped by the question people ask, not by what the tool is called. */
export const toolGroups = [
  { key: 'buy', tools: ['inst', 'buy', 'rent'] },
  { key: 'borrow', tools: ['loan', 'debt'] },
  { key: 'save', tools: ['goal', 'gam', 'cert', 'inf', 'free'] },
  { key: 'duty', tools: ['zak'] },
] as const;

export type ToolKey = (typeof toolGroups)[number]['tools'][number];
