import { Injectable } from '@angular/core';
import { Observable, map, catchError, of } from 'rxjs';
import { ApiService } from '../../../core/api/api.service';
import { FundListItemDto } from '../../../shared/models/funds.model';

export type FundBucketKey = 'fi' | 'core' | 'gold' | 'secDef' | 'secGrowth';

export interface RecommendedFundMatch {
  key: FundBucketKey;
  categoryLabel: string;
  amount: number;
  pct: number;
  fund: FundListItemDto | null;
  filterQueryParams: Record<string, string>;
  reasonAr: string;
}

@Injectable({
  providedIn: 'root'
})
export class FundRecommenderService {
  constructor(private readonly api: ApiService) {}

  getBestFundsForBuckets(
    buckets: Array<{ key: FundBucketKey; categoryLabel: string; amount: number; pct: number }>,
    halalOnly: boolean
  ): Observable<RecommendedFundMatch[]> {
    return this.api.getFunds({
      page: 1,
      pageSize: 100,
      isIslamic: halalOnly ? true : undefined,
      sortBy: 'return1y',
      sortDir: 'desc'
    }).pipe(
      map((res) => {
        const items = res?.items || [];
        const usedIds = new Set<number>();
        return buckets.map((b) => this.pickBestForBucket(b, items, halalOnly, usedIds));
      }),
      catchError(() =>
        of(
          buckets.map((b) => ({
            ...b,
            fund: null,
            filterQueryParams: this.queryForBucket(b.key, halalOnly),
            reasonAr: 'تعذر تحميل قائمة الصناديق الحية حالياً — يمكنك تصفح الفئة مباشرة.'
          }))
        )
      )
    );
  }

  private pickBestForBucket(
    bucket: { key: FundBucketKey; categoryLabel: string; amount: number; pct: number },
    allFunds: FundListItemDto[],
    halalOnly: boolean,
    usedIds: Set<number>
  ): RecommendedFundMatch {
    const pool = halalOnly ? allFunds.filter((f) => f.isIslamic) : allFunds;
    const candidates = pool.filter((f) => this.matchesBucket(f, bucket.key));
    const ranked = (candidates.length ? candidates : pool).slice().sort((a, b) => {
      const scoreA = (a.totalScore ?? 0) * 10 + (a.return1Y ?? 0);
      const scoreB = (b.totalScore ?? 0) * 10 + (b.return1Y ?? 0);
      return scoreB - scoreA;
    });

    const best = ranked.find((f) => !usedIds.has(f.id)) ?? ranked[0] ?? null;
    if (best) usedIds.add(best.id);
    const reasonAr = best
      ? `الأعلى تقييماً وعائداً في فئة ${bucket.categoryLabel}${halalOnly ? ' (متوافق شرعياً)' : ''}.`
      : `تصفح صناديق فئة ${bucket.categoryLabel} المتاحة في ميزان.`;

    return {
      key: bucket.key,
      categoryLabel: bucket.categoryLabel,
      amount: bucket.amount,
      pct: bucket.pct,
      fund: best,
      filterQueryParams: this.queryForBucket(bucket.key, halalOnly),
      reasonAr
    };
  }

  private matchesBucket(f: FundListItemDto, key: FundBucketKey): boolean {
    const text = `${f.typeSlug || ''} ${f.classificationSlug || ''} ${f.typeNameAr || ''} ${f.typeNameEn || ''} ${f.nameAr || ''} ${f.nameEn || ''}`.toLowerCase();
    if (key === 'fi') {
      return /money|fixed|cash|income|نقد|سيول|دخل ثابت|أذون|عائد ثابت/.test(text);
    }
    if (key === 'gold') {
      return /gold|precious|metal|ذهب|معادن|سبائك/.test(text);
    }
    if (key === 'core') {
      return /index|egx|equity|shariah|مؤشر|أسهم|عامة/.test(text) && !/gold|ذهب/.test(text);
    }
    if (key === 'secDef') {
      return /balanced|defensive|consumer|dividend|متوازن|استهلاك|توزيعات/.test(text);
    }
    // secGrowth
    return /growth|sector|equity|نمو|قطاع|عقار|صناع|تكنولوج/.test(text);
  }

  private queryForBucket(key: FundBucketKey, halalOnly: boolean): Record<string, string> {
    const base: Record<string, string> = halalOnly ? { isIslamic: 'true' } : {};
    if (key === 'fi') return { ...base, sortBy: 'return1y' };
    if (key === 'gold') return { ...base, search: 'ذهب' };
    if (key === 'core') return { ...base, sortBy: 'return1y' };
    return base;
  }
}
