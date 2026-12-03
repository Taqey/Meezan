import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, catchError, forkJoin, map, of } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface OverviewFundItem {
  id: number;
  slug: string;
  nameAr: string;
  managerNameAr: string;
  category: string;
  nav: number | null;
  return1Y: number | null;
  returnDaily: number | null;
  shariahCompliant: boolean;
}

export interface OverviewIndexItem {
  code: string;
  nameAr: string;
  lastValue: number | null;
  changePct: number | null;
  shariahCompliancePct: number | null;
  stockCount: number;
}

export interface OverviewSnapshot {
  totalFunds: number;
  shariahFunds: number;
  totalStocks: number;
  shariahStocks: number;
  totalIndices: number;
  topFunds: OverviewFundItem[];
  indices: OverviewIndexItem[];
}

export interface TerminalPageResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
}

export interface TerminalFundRow {
  id: number;
  slug: string;
  nameAr: string;
  managerNameAr: string;
  typeNameAr: string;
  nav: number | null;
  returnDaily: number | null;
  return1Y: number | null;
  managementFee: number | null;
  riskLevel: string;
  isIslamic: boolean;
}

export interface TerminalStockRow {
  ticker: string;
  nameAr: string;
  sectorNameAr: string;
  closePrice: number | null;
  changePct: number | null;
  fairValue: number | null;
  upsidePct: number | null;
  shariahStatus: string;
}

@Injectable({ providedIn: 'root' })
export class MeezanGatewayService {
  private readonly base = `${environment.apiBaseUrl}/api`;

  constructor(private readonly http: HttpClient) {}

  getOverview(): Observable<OverviewSnapshot> {
    return this.http.get<any>(`${this.base}/public/overview`).pipe(
      map((res) => this.normalizeOverview(res)),
      catchError(() => this.fallbackOverview())
    );
  }

  private fallbackOverview(): Observable<OverviewSnapshot> {
    return forkJoin({
      stats: this.http.get<any>(`${this.base}/funds/stats`).pipe(catchError(() => of({}))),
      funds: this.http.get<any>(`${this.base}/funds?page=1&pageSize=6&sortBy=return1Y&sortDir=desc`).pipe(catchError(() => of({ items: [] }))),
      indices: this.http.get<any[]>(`${this.base}/indices`).pipe(catchError(() => of([]))),
      stocks: this.http.get<any>(`${this.base}/stocks?page=1&pageSize=1`).pipe(catchError(() => of({ totalCount: 261 })))
    }).pipe(
      map(({ stats, funds, indices, stocks }) =>
        this.normalizeOverview({
          totalFunds: stats?.totalCount ?? 172,
          shariahFunds: stats?.islamicCount ?? 31,
          totalStocks: stocks?.totalCount ?? 261,
          shariahStocks: 176,
          totalIndices: Array.isArray(indices) ? indices.length : 8,
          topFunds: funds?.items ?? [],
          indices: Array.isArray(indices) ? indices : []
        })
      )
    );
  }

  private normalizeOverview(raw: any): OverviewSnapshot {
    const topFunds: OverviewFundItem[] = (raw?.topFunds ?? []).slice(0, 6).map((f: any) => ({
      id: Number(f.id ?? 0),
      slug: String(f.slug ?? f.id ?? ''),
      nameAr: String(f.nameAr ?? f.name ?? 'صندوق استثماري'),
      managerNameAr: String(f.assetManagerNameAr ?? f.managerNameAr ?? f.assetManagerName ?? 'مدير أصول'),
      category: String(f.effectiveTypeNameAr ?? f.categoryNameAr ?? f.typeNameAr ?? 'متنوع'),
      nav: f.nav != null ? Number(f.nav) : (f.lastNav != null ? Number(f.lastNav) : null),
      return1Y: f.return1Y != null ? Number(f.return1Y) : null,
      returnDaily: f.returnDaily != null ? Number(f.returnDaily) : null,
      shariahCompliant: Boolean(f.isIslamic ?? f.shariahCompliant)
    }));

    const indices: OverviewIndexItem[] = (raw?.indices ?? []).map((idx: any) => ({
      code: String(idx.code ?? ''),
      nameAr: String(idx.nameAr ?? idx.code ?? ''),
      lastValue: idx.lastValue != null ? Number(idx.lastValue) : null,
      changePct: idx.changePct != null ? Number(idx.changePct) : null,
      shariahCompliancePct: idx.shariahCompliancePct != null ? Number(idx.shariahCompliancePct) : null,
      stockCount: Number(idx.stockCount ?? idx.constituentCount ?? 0)
    }));

    return {
      totalFunds: Number(raw?.totalFunds ?? 172),
      shariahFunds: Number(raw?.shariahFunds ?? 31),
      totalStocks: Number(raw?.totalStocks ?? 261),
      shariahStocks: Number(raw?.shariahStocks ?? 176),
      totalIndices: Number(raw?.totalIndices ?? indices.length ?? 8),
      topFunds,
      indices
    };
  }

  getFunds(opts: {
    search?: string;
    isIslamic?: boolean | null;
    sortBy?: string;
    sortDir?: string;
    page?: number;
    pageSize?: number;
  }): Observable<TerminalPageResult<TerminalFundRow>> {
    let params = new HttpParams()
      .set('page', String(opts.page ?? 1))
      .set('pageSize', String(opts.pageSize ?? 20))
      .set('sortBy', opts.sortBy ?? 'return1Y')
      .set('sortDir', opts.sortDir ?? 'desc');
    if (opts.search?.trim()) params = params.set('search', opts.search.trim());
    if (opts.isIslamic != null) params = params.set('isIslamic', String(opts.isIslamic));

    return this.http.get<any>(`${this.base}/funds`, { params }).pipe(
      map((res) => ({
        items: (res?.items ?? []).map((f: any) => ({
          id: Number(f.id ?? 0),
          slug: String(f.slug ?? f.id ?? ''),
          nameAr: String(f.nameAr ?? f.name ?? ''),
          managerNameAr: String(f.assetManagerNameAr ?? f.assetManagerName ?? ''),
          typeNameAr: String(f.effectiveTypeNameAr ?? f.typeNameAr ?? f.categoryNameAr ?? 'عام'),
          nav: f.nav != null ? Number(f.nav) : (f.lastNav != null ? Number(f.lastNav) : null),
          returnDaily: f.returnDaily != null ? Number(f.returnDaily) : null,
          return1Y: f.return1Y != null ? Number(f.return1Y) : null,
          managementFee: f.managementFee != null ? Number(f.managementFee) : null,
          riskLevel: String(f.riskLevelAr ?? f.riskLevel ?? 'متوسط'),
          isIslamic: Boolean(f.isIslamic)
        })),
        totalCount: Number(res?.totalCount ?? 0),
        page: Number(res?.page ?? opts.page ?? 1),
        pageSize: Number(res?.pageSize ?? opts.pageSize ?? 20)
      }))
    );
  }

  getStocks(opts: {
    search?: string;
    shariahStatus?: string | null;
    sortBy?: string;
    sortDir?: string;
    page?: number;
    pageSize?: number;
  }): Observable<TerminalPageResult<TerminalStockRow>> {
    let params = new HttpParams()
      .set('page', String(opts.page ?? 1))
      .set('pageSize', String(opts.pageSize ?? 20));
    if (opts.search?.trim()) params = params.set('search', opts.search.trim());
    if (opts.shariahStatus) params = params.set('shariahStatus', opts.shariahStatus);
    if (opts.sortBy) params = params.set('sortBy', opts.sortBy);
    if (opts.sortDir) params = params.set('sortDir', opts.sortDir);

    return this.http.get<any>(`${this.base}/stocks`, { params }).pipe(
      map((res) => ({
        items: (res?.items ?? []).map((s: any) => {
          const close = s.closePrice != null ? Number(s.closePrice) : (s.lastPrice != null ? Number(s.lastPrice) : null);
          const fv = s.fairValue != null ? Number(s.fairValue) : null;
          const upside = close && fv && close > 0 ? ((fv - close) / close) * 100 : null;
          return {
            ticker: String(s.ticker ?? s.symbol ?? ''),
            nameAr: String(s.nameAr ?? s.companyNameAr ?? s.ticker ?? ''),
            sectorNameAr: String(s.sectorNameAr ?? s.sectorName ?? 'عام'),
            closePrice: close,
            changePct: s.changePct != null ? Number(s.changePct) : null,
            fairValue: fv,
            upsidePct: upside,
            shariahStatus: String(s.shariahStatus ?? 'Unknown')
          };
        }),
        totalCount: Number(res?.totalCount ?? 0),
        page: Number(res?.page ?? opts.page ?? 1),
        pageSize: Number(res?.pageSize ?? opts.pageSize ?? 20)
      }))
    );
  }

  getIndices(): Observable<OverviewIndexItem[]> {
    return this.http.get<any[]>(`${this.base}/indices`).pipe(
      map((list) =>
        (list ?? []).map((idx) => ({
          code: String(idx.code ?? ''),
          nameAr: String(idx.nameAr ?? idx.code ?? ''),
          lastValue: idx.lastValue != null ? Number(idx.lastValue) : null,
          changePct: idx.changePct != null ? Number(idx.changePct) : null,
          shariahCompliancePct: idx.shariahCompliancePct != null ? Number(idx.shariahCompliancePct) : null,
          stockCount: Number(idx.stockCount ?? idx.constituentCount ?? 0)
        }))
      )
    );
  }
}
