import type { LearningLessonDto } from '@meezan/core/types/LearningLessonDto';
import { apiClient } from '@/lib/apiClient';

export async function getLessonBySlug(slug: string): Promise<LearningLessonDto> {
  return apiClient.request<LearningLessonDto>(
    `/api/public/learn/${encodeURIComponent(slug)}`
  );
}
