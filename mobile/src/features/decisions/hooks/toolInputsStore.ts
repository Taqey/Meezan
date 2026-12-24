import { create } from 'zustand';
import { kv } from '@/lib/storage/kv';
import type { ToolKey } from './toolList';

const KEY = 'toolInputs';
export type ToolInputs = Record<string, number>;

interface ToolInputsState {
  inputs: Partial<Record<ToolKey, ToolInputs>>;
  save(tool: ToolKey, inputs: ToolInputs): void;
}

const saved = (): Partial<Record<ToolKey, ToolInputs>> => {
  try {
    return JSON.parse(kv.get(KEY) ?? '{}') as Partial<Record<ToolKey, ToolInputs>>;
  } catch {
    return {};
  }
};

/** The last numbers used in each tool stay on the phone. */
export const useToolInputs = create<ToolInputsState>((set, get) => ({
  inputs: saved(),
  save: (tool, values) => { const inputs = { ...get().inputs, [tool]: values }; set({ inputs }); kv.set(KEY, JSON.stringify(inputs)); },
}));
