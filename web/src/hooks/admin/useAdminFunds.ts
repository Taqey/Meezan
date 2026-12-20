import { useCallback, useState } from 'react';
import { apiFetch, formatApiError } from '@/lib/api';
import type { FundSearchItem } from '@/components/admin/types';

export function useAdminFunds(params: {
  setBusyOp: (op: string | null) => void;
  notify: (text: string, tone?: 'ok' | 'err', logTitle?: string) => void;
}) {
  const { setBusyOp, notify } = params;

  const [fundQ, setFundQ] = useState('');
  const [fundResults, setFundResults] = useState<FundSearchItem[]>([]);
  const [selectedFund, setSelectedFund] = useState<FundSearchItem | null>(null);

  const searchFunds = useCallback(async () => {
    const res = await apiFetch<{ items?: FundSearchItem[] }>(
      `/api/admin/funds/funds?search=${encodeURIComponent(fundQ)}&page=1&pageSize=20`,
      { auth: true }
    );
    setFundResults(res?.items || []);
  }, [fundQ]);

  const saveFund = useCallback(
    async (e: React.FormEvent) => {
      e.preventDefault();
      if (!selectedFund) return;
      setBusyOp('save-fund');
      try {
        await apiFetch(`/api/admin/funds/funds/${selectedFund.id}`, {
          method: 'PATCH',
          auth: true,
          body: JSON.stringify({
            nameAr: selectedFund.nameAr,
            nameEn: selectedFund.nameEn,
            descriptionAr: selectedFund.descriptionAr,
            isIslamic: selectedFund.isIslamic,
            isFeatured: selectedFund.isFeatured,
            managementFee: selectedFund.managementFee,
          }),
        });
        notify(`تم حفظ تعديلات الصندوق "${selectedFund.nameAr}".`, 'ok', 'تعديل صندوق');
      } catch (err) {
        notify(formatApiError(err, 'تعذر حفظ الصندوق.', true), 'err', 'تعديل صندوق');
      } finally {
        setBusyOp(null);
      }
    },
    [selectedFund, setBusyOp, notify]
  );

  return {
    fundQ,
    setFundQ,
    fundResults,
    selectedFund,
    setSelectedFund,
    searchFunds,
    saveFund,
  };
}
