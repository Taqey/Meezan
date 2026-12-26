export type AdminRoleName =
  | 'SuperAdmin'
  | 'MarketOps'
  | 'SupportCRM'
  | 'ContentEditor'
  | 'Analyst';

export type AdminPermission =
  | 'overview.read'
  | 'jobs.run'
  | 'market.write'
  | 'users.read'
  | 'users.manage'
  | 'support.read'
  | 'support.manage'
  | 'content.write'
  | 'audit.read'
  | 'system.manage';

export type AdminSectionId =
  | 'overview'
  | 'scraping'
  | 'users'
  | 'support'
  | 'reference';

export interface AdminPermissionsDto {
  userId: string;
  role: AdminRoleName | string;
  roles: string[];
  permissions: AdminPermission[];
}

export interface StorageHealthDto {
  sql: boolean;
  mongo: boolean;
  redis: boolean | null;
  outboxWaiting: number | null;
}

export interface JobDto {
  name: string;
  isEnabled: boolean;
  schedule: string;
  isRunning: boolean;
  lastRunAt: string | null;
  lastRunSucceeded: boolean | null;
}

export interface SyncResultDto {
  updated: number;
  skipped: number;
  notes: string[];
}

export interface SyncRunDto {
  source: string;
  startedAt: string;
  finishedAt: string;
  succeeded: boolean;
  updated: number;
  skipped: number;
  notes: string[];
  durationMs: number;
}

export interface AdminAuditDto {
  entityId: string;
  changedBy: string;
  changedAt: string;
  before: string | null;
  after: string | null;
  entity: string | null;
  action: string | null;
}

export type StatementQuarter = 'Q1' | 'Q2' | 'Q3' | 'Q4';
export type StatementType = 'Consolidated' | 'Standalone';

export interface FinancialStatementDto {
  id: string;
  ticker: string;
  year: number;
  quarter: StatementQuarter | string;
  statementType: StatementType | string;
  fileName: string;
  contentType: string;
  fileSizeBytes: number;
  status: string;
  uploadedAt: string;
  uploadedBy: string | null;
}

export interface AdminUserRowDto {
  id: string;
  email: string;
  fullName: string | null;
  role: string;
  emailConfirmed: boolean;
  twoFactorEnabled: boolean;
  isSuspended: boolean;
  createdAt: string;
}

export interface AdminUserDetailDto {
  id: string;
  email: string;
  firstName: string | null;
  lastName: string | null;
  role: string;
  roles: string[];
  emailConfirmed: boolean;
  twoFactorEnabled: boolean;
  isSuspended: boolean;
  lockoutEnd: string | null;
  createdAt: string;
  expensesCount: number;
  holdingsCount: number;
  supportMessagesCount: number;
}

export interface AdminSupportMessageDto {
  id: number;
  userId: string;
  userEmail: string | null;
  topic: string;
  message: string;
  about: string | null;
  status: 'open' | 'resolved' | string;
  createdAt: string;
  handledAt: string | null;
}

export interface AdminAssumptionDto {
  key: string;
  value: number;
  asOf: string;
  updatedAt: string;
  source: string | null;
  updatedBy: string | null;
}

export interface AdminGoldDto {
  karat: number;
  pricePerGram: number;
  pricedOn: string;
  source: string;
  updatedAt: string;
  buyPerGram: number | null;
  pricedAt: string | null;
}

export interface AdminReferenceDto {
  assumptions: AdminAssumptionDto[];
  gold: AdminGoldDto[];
}

export interface RoleMeta {
  labelAr: string;
  descriptionAr: string;
  permissions: AdminPermission[];
}

export const ADMIN_ROLE_CATALOG: Record<AdminRoleName, RoleMeta> = {
  SuperAdmin: {
    labelAr: 'المدير العام',
    descriptionAr: 'صلاحيات كاملة على النظام والوظائف والمستخدمين والثوابت',
    permissions: [
      'overview.read',
      'jobs.run',
      'market.write',
      'users.read',
      'users.manage',
      'support.read',
      'support.manage',
      'content.write',
      'audit.read',
      'system.manage',
    ],
  },
  MarketOps: {
    labelAr: 'عمليات السوق والبيانات',
    descriptionAr: 'إدارة وظائف السحب وتحديث الأسعار والثوابت الاقتصادية',
    permissions: ['overview.read', 'jobs.run', 'market.write', 'audit.read'],
  },
  SupportCRM: {
    labelAr: 'الدعم وإدارة العملاء',
    descriptionAr: 'متابعة رسائل الدعم وحسابات المستخدمين',
    permissions: [
      'overview.read',
      'users.read',
      'users.manage',
      'support.read',
      'support.manage',
      'audit.read',
    ],
  },
  ContentEditor: {
    labelAr: 'محرر المحتوى',
    descriptionAr: 'إدارة محتوى الأكاديمية ومتابعة سجل التعديلات',
    permissions: ['overview.read', 'content.write', 'audit.read'],
  },
  Analyst: {
    labelAr: 'محلل (قراءة فقط)',
    descriptionAr: 'استعراض مؤشرات الصحة والبيانات وسجل السحب بدون تعديل',
    permissions: ['overview.read', 'users.read', 'support.read', 'audit.read'],
  },
};
