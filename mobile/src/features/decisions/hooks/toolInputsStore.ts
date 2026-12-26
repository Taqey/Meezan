import { create } from 'zustand';
import { userKv } from '@/lib/session/userKv';
import type { ToolKey } from './toolList';

const KEY = 'toolInputs';
export type ToolInputs = Record<string, number>;

interface ToolInputsState {
  inputs: Partial<Record<ToolKey, ToolInputs>>;
  save(tool: ToolKey, inputs: ToolInputs): void;
}

const saved = (): ToolInputsState['inputs'] => {
  try {
    return JSON.parse(userKv.get(KEY) ?? '{}') as ToolInputsState['inputs'];
  } catch {
    return {};
  }
};

/** The last numbers used in each tool stay on the phone, for this person only. */
export const useToolInputs = create<ToolInputsState>((set, get) => ({
  inputs: saved(),
  save: (tool, values) => { const inputs = { ...get().inputs, [tool]: values }; set({ inputs }); userKv.set(KEY, JSON.stringify(inputs)); },
}));

userKv.keep(KEY, () => useToolInputs.setState({ inputs: saved() }), { cache: true });
