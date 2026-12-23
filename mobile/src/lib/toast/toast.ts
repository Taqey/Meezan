import { useToast } from './toastStore';

/** Says what just happened, with an undo when it can be undone. */
export function toast(text: string, options?: { undo?: () => void; long?: boolean }): void {
  useToast.getState().show(text, options);
}
