export const isEmail = (text: string): boolean => /^\S+@\S+\.\S{2,}$/.test(text.trim());

export const passwordRules = [
  { key: 'length', test: (v: string) => v.length >= 8 },
  { key: 'lower', test: (v: string) => /[a-z]/.test(v) },
  { key: 'digit', test: (v: string) => /\d/.test(v) },
] as const;

export const isPassword = (text: string): boolean => passwordRules.every((rule) => rule.test(text));
