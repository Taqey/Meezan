import type { ReactNode } from 'react';
import { create } from 'zustand';

interface PortalState {
  layers: { id: string; node: ReactNode }[];
  put(id: string, node: ReactNode): void;
  drop(id: string): void;
}

export const usePortals = create<PortalState>((set) => ({
  layers: [],
  put: (id, node) => set(({ layers }) => ({ layers: layers.some((l) => l.id === id) ? layers.map((l) => (l.id === id ? { id, node } : l)) : [...layers, { id, node }] })),
  drop: (id) => set(({ layers }) => ({ layers: layers.filter((l) => l.id !== id) })),
}));
