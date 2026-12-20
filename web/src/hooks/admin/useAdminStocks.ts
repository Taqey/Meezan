import { useCallback, useState } from 'react';
import { apiFetch, formatApiError, unwrapPaginationItems, type PaginatedOrList } from '@/lib/api';
import type { StockSearchItem } from '@/components/admin/types';

export function useAdminStocks(params: {
  setBusyOp: (op: string | null) => void;
  notify: (text: string, tone?: 'ok' | 'err', logTitle?: string) => void;
}) {
  const { setBusyOp, notify } = params;

  const [stockQ, setStockQ] = useState('');
  const [stockResults, setStockResults] = useState<StockSearchItem[]>([]);
  const [selectedStock, setSelectedStock] = useState<StockSearchItem | null>(null);
  const [marketPatch, setMarketPatch] = useState({
    closingPrice: '',
    fairValue: '',
    peRatio: '',
    pbRatio: '',
    eps: '',
  });
  const [bulkPegJson, setBulkPegJson] = useState(
    '[\n  { "ticker": "COMI", "earningsGrowthRate": 22.5, "epsGrowthRate": 24.0 }\n]'
  );

  const searchStocks = useCallback(async () => {
    const res = await apiFetch<PaginatedOrList<StockSearchItem>>(
      `/api/admin/stocks-management/search?q=${encodeURIComponent(stockQ)}`,
      { auth: true }
    );
    setStockResults(unwrapPaginationItems<StockSearchItem>(res));
  }, [stockQ]);

  const saveStockFull = useCallback(
    async (e: React.FormEvent) => {
      e.preventDefault();
      if (!selectedStock) return;
      setBusyOp('save-stock');
      try {
        await apiFetch(`/api/admin/stocks-management/${selectedStock.id}`, {
          method: 'PATCH',
          auth: true,
          body: JSON.stringify({
            ticker: selectedStock.ticker,
            nameAr: selectedStock.nameAr,
            nameEn: selectedStock.nameEn,
            isActive: selectedStock.isActive,
          }),
        });
        const body: Record<string, number> = {};
        if (marketPatch.closingPrice) body.closingPrice = Number(marketPatch.closingPrice);
        if (marketPatch.fairValue) body.fairValue = Number(marketPatch.fairValue);
        if (marketPatch.peRatio) body.peRatio = Number(marketPatch.peRatio);
        if (marketPatch.pbRatio) body.pbRatio = Number(marketPatch.pbRatio);
        if (marketPatch.eps) body.eps = Number(marketPatch.eps);
        if (Object.keys(body).length > 0) {
          await apiFetch(`/api/admin/market-data/${encodeURIComponent(selectedStock.ticker)}`, {
            method: 'PATCH',
            auth: true,
            body: JSON.stringify(body),
          });
        }
        notify(`تم حفظ تعديلات السهم ${selectedStock.ticker} بنجاح.`, 'ok', 'تعديل سهم');
      } catch (err) {
        notify(formatApiError(err, 'تعذر الحفظ.', true), 'err', 'تعديل سهم');
      } finally {
        setBusyOp(null);
      }
    },
    [selectedStock, marketPatch, setBusyOp, notify]
  );

  const importGrowthPeg = useCallback(async () => {
    setBusyOp('peg-import');
    try {
      const parsed = JSON.parse(bulkPegJson);
      const res = await apiFetch<{ updated: number }>('/api/admin/stocks-management/growth-peg/import', {
        method: 'POST',
        auth: true,
        body: JSON.stringify(parsed),
      });
      notify(`تم تحديث النمو و PEG Ratio لـ ${res.updated} سهم بنجاح.`, 'ok', 'استيراد PEG');
    } catch (err) {
      notify(formatApiError(err, 'تأكد من صحة صيغة JSON.', true), 'err', 'استيراد PEG');
    } finally {
      setBusyOp(null);
    }
  }, [bulkPegJson, setBusyOp, notify]);

  const syncGrowthPegFromSws = useCallback(async () => {
    setBusyOp('peg-sws');
    try {
      const res = await apiFetch<{ updated: number; fetched: number }>(
        '/api/admin/stocks-management/growth-peg/sync',
        { method: 'POST', auth: true }
      );
      notify(`تم سحب ${res.fetched} سهم وتحديث Growth & PEG لـ ${res.updated} سهم.`, 'ok', 'مزامنة SWS');
    } catch (err) {
      notify(formatApiError(err, 'تعذر المزامنة من Simply Wall St.', true), 'err', 'مزامنة SWS');
    } finally {
      setBusyOp(null);
    }
  }, [setBusyOp, notify]);

  return {
    stockQ,
    setStockQ,
    stockResults,
    selectedStock,
    setSelectedStock,
    marketPatch,
    setMarketPatch,
    bulkPegJson,
    setBulkPegJson,
    searchStocks,
    saveStockFull,
    importGrowthPeg,
    syncGrowthPegFromSws,
  };
}
