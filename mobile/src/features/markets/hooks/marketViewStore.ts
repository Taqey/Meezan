import { create } from 'zustand';

/** List or map: the choice stays while moving around the market. */
export const useMarketView = create<{ map: boolean; set(map: boolean): void }>((set) => ({ map: false, set: (map) => set({ map }) }));
