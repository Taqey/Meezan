import type { PaginatedOrList } from '@/core/api/PaginatedOrList';
import type { PaginationDto } from '@/core/api/PaginationDto';
import { unwrapPagination } from '@/core/api/unwrapPagination';
import type { LearningLessonDto } from '@/core/types/LearningLessonDto';
import { apiClient } from '@/lib/apiClient';

export async function getLessons(): Promise<PaginationDto<LearningLessonDto>> {
  const payload = await apiClient.request<PaginatedOrList<LearningLessonDto>>(
    '/api/public/learn'
  );
  return unwrapPagination(payload);
}
