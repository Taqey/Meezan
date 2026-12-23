import type { PaginatedOrList } from '@meezan/core/api/PaginatedOrList';
import type { PaginationDto } from '@meezan/core/api/PaginationDto';
import { unwrapPagination } from '@meezan/core/api/unwrapPagination';
import type { LearningLessonDto } from '@meezan/core/types/LearningLessonDto';
import { apiClient } from '@/lib/apiClient';

export async function getLessons(): Promise<PaginationDto<LearningLessonDto>> {
  const payload = await apiClient.request<PaginatedOrList<LearningLessonDto>>(
    '/api/public/learn'
  );
  return unwrapPagination(payload);
}
