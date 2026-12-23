import { api } from '@/lib/apiClient';

export const undoMovement = (id: number) => api.delete(`/money/movements/${id}`);
