/** The 13 questions in order, with the values the server expects. `part` is the group each one belongs to. */
export const investQuestions = [
  { key: 'g', part: 0, values: ['amn', 'flt', 'car', 'edu', 'grw'] },
  { key: 'n', part: 0, values: ['yes', 'may', 'no'] },
  { key: 'h', part: 0, values: [1, 2, 4, 7] },
  { key: 's1', part: 1, values: [0, 5, 10] },
  { key: 's2', part: 1, values: [0, 5, 10] },
  { key: 's3', part: 1, values: [0, 5, 10] },
  { key: 's4', part: 1, values: [0, 5, 10] },
  { key: 's5', part: 1, values: [0, 5, 10] },
  { key: 's6', part: 1, values: [0, 5, 10] },
  { key: 's7', part: 1, values: [0, 5, 10] },
  { key: 'gd', part: 2, values: ['yes', 'no'] },
  { key: 'sh', part: 2, values: ['sh', 'all'] },
  { key: 'tm', part: 2, values: ['self', 'off'] },
] as const;

/** Where a new group of questions begins, for the gaps between the dots. */
export const partStarts = [3, 10] as const;
