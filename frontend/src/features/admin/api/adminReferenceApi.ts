import { apiClient } from '@/lib/apiClient';
import type { AdminReferenceDto } from './adminTypes';

export interface SaveAssumptionPayload {
  value: number;
  asOf: string;
  source: string;
}

export interface SaveGoldPayload {
  pricePerGram: number;
  pricedOn: string;
  source: string;
  buyPerGram?: number | null;
}

export const adminReferenceApi = {
  async getReference(): Promise<AdminReferenceDto> {
    return apiClient.request<AdminReferenceDto>('/api/v1/admin/reference', {
      auth: true,
      skipCache: true,
    });
  },

  async updateAssumption(key: string, body: SaveAssumptionPayload): Promise<void> {
    await apiClient.request<unknown>(
      `/api/v1/admin/reference/assumptions/${encodeURIComponent(key)}`,
      {
        method: 'PUT',
        auth: true,
        body: JSON.stringify(body),
      }
    );
  },

  async updateGold(karat: number, body: SaveGoldPayload): Promise<void> {
    await apiClient.request<unknown>(`/api/v1/admin/reference/gold/${karat}`, {
      method: 'PUT',
      auth: true,
      body: JSON.stringify(body),
    });
  },
};
