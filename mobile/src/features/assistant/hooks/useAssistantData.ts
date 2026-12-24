import { useQuery } from '@tanstack/react-query';
import { ApiError } from '@/lib/api/ApiError';
import { keys } from '@/lib/queries/keys';
import { assistantApi } from '../api/assistantApi';

/** The reads of the assistant. The plan answers 404 until every question is answered. */
export const useOverview = () => useQuery({ queryKey: keys.assistant, queryFn: ({ signal }) => assistantApi.overview(signal) });
export const useEmergency = () => useQuery({ queryKey: keys.emergency, queryFn: ({ signal }) => assistantApi.emergency(signal) });
export const useGap = () => useQuery({ queryKey: keys.gap, queryFn: ({ signal }) => assistantApi.gap(signal) });
export const useHealth = (enabled: boolean) => useQuery({ queryKey: [...keys.assistant, 'health'], enabled, queryFn: ({ signal }) => assistantApi.health(signal) });
export const useAssessment = () => useQuery({ queryKey: keys.assessment, queryFn: ({ signal }) => assistantApi.assessment(signal) });
export const usePlan = () => useQuery({ queryKey: keys.plan, retry: (n, e) => n < 1 && !(e instanceof ApiError && e.status === 404), queryFn: ({ signal }) => assistantApi.plan(signal) });
