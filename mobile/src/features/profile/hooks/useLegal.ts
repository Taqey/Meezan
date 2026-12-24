import type { LegalDocumentDto } from '@meezan/core/contracts/account/LegalDocumentDto';
import { useQuery } from '@tanstack/react-query';
import { keys } from '@/lib/queries/keys';
import { useLocale } from '@/providers/useLocale';
import { profileApi } from '../api/profileApi';

export function useLegal(kind: LegalDocumentDto['kind']) {
  const { lang } = useLocale();
  return useQuery({ queryKey: [...keys.legal, kind, lang], queryFn: ({ signal }) => profileApi.legal(kind, signal) });
}
