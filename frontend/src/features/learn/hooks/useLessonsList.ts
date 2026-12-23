'use client';

import { useEffect, useState } from 'react';
import { formatApiError } from '@meezan/core/api/formatApiError';
import type { LearningLessonDto } from '@meezan/core/types/LearningLessonDto';
import { getLessons } from '../api/getLessons';

export function useLessonsList() {
  const [items, setItems] = useState<LearningLessonDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const load = () => {
    setLoading(true);
    setError(null);
    getLessons()
      .then((res) => setItems(res.items))
      .catch((err) => setError(formatApiError(err, 'Failed to load lessons', true)))
      .finally(() => setLoading(false));
  };

  useEffect(() => {
    load();
  }, []);

  return { items, loading, error, retry: load };
}
