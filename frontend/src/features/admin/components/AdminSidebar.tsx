'use client';

import React from 'react';
import {
  Activity,
  Database,
  Headphones,
  LayoutDashboard,
  LogOut,
  SlidersHorizontal,
  Users,
  X,
} from 'lucide-react';
import { BrandLogo } from '@/components/ui/BrandLogo';
import {
  ADMIN_ROLE_CATALOG,
  type AdminRoleName,
  type AdminSectionId,
} from '../api/adminTypes';

export interface AdminSidebarProps {
  activeSection: AdminSectionId;
  visibleSections: AdminSectionId[];
  activeRole: AdminRoleName;
  isDemoPreview: boolean;
  mobileOpen: boolean;
  onSelectSection: (section: AdminSectionId) => void;
  onCloseMobile: () => void;
  onLogout: () => void;
}

const SECTION_META: Record<
  AdminSectionId,
  { labelAr: string; icon: React.ComponentType<{ className?: string }> }
> = {
  overview: { labelAr: 'النظرة العامة وصحة النظام', icon: LayoutDashboard },
  scraping: { labelAr: 'السحب والسجلات الموحدة', icon: Activity },
  users: { labelAr: 'إدارة المستخدمين (CRM)', icon: Users },
  support: { labelAr: 'صندوق الدعم الفني', icon: Headphones },
  reference: { labelAr: 'ثوابت السوق والدهب', icon: SlidersHorizontal },
};

export function AdminSidebar({
  activeSection,
  visibleSections,
  activeRole,
  isDemoPreview,
  mobileOpen,
  onSelectSection,
  onCloseMobile,
  onLogout,
}: AdminSidebarProps) {
  const roleInfo = ADMIN_ROLE_CATALOG[activeRole];

  const navContent = (
    <div className="flex h-full flex-col bg-[#06281E] text-white">
      <div className="flex items-center justify-between px-5 py-5 border-b border-white/10">
        <div className="flex items-center gap-3">
          <div className="h-9 w-9 rounded-xl bg-white/10 text-[#10B981] flex items-center justify-center shrink-0">
            <BrandLogo size={20} />
          </div>
          <div className="min-w-0">
            <div className="text-base font-bold tracking-tight">ميزان CRM</div>
            <div className="text-[11px] text-emerald-200/80 truncate">
              {roleInfo.labelAr} ({activeRole})
            </div>
          </div>
        </div>
        <button
          type="button"
          onClick={onCloseMobile}
          aria-label="إغلاق القائمة"
          className="lg:hidden h-10 w-10 rounded-xl hover:bg-white/10 flex items-center justify-center text-white/80 cursor-pointer"
        >
          <X className="h-5 w-5" />
        </button>
      </div>

      {isDemoPreview ? (
        <div className="mx-4 mt-4 rounded-xl bg-amber-400/15 border border-amber-300/30 px-3 py-2 text-xs text-amber-100">
          وضع المعاينة التجريبي (Dev) — البيانات الحية تحتاج تسجيل دخول
        </div>
      ) : null}

      <nav className="flex-1 px-3 py-4 space-y-1.5 overflow-y-auto" aria-label="أقسام لوحة الإدارة">
        {visibleSections.map((id) => {
          const item = SECTION_META[id];
          const Icon = item.icon;
          const isActive = activeSection === id;
          return (
            <button
              key={id}
              type="button"
              onClick={() => {
                onSelectSection(id);
                onCloseMobile();
              }}
              className={`w-full min-h-[46px] flex items-center gap-3 rounded-xl px-3.5 text-sm font-medium transition-colors cursor-pointer ${
                isActive
                  ? 'bg-[#10B981] text-[#06150F] font-bold shadow-sm'
                  : 'text-emerald-50/85 hover:bg-white/10 hover:text-white'
              }`}
            >
              <Icon className="h-4.5 w-4.5 shrink-0" />
              <span className="truncate">{item.labelAr}</span>
            </button>
          );
        })}
      </nav>

      <div className="p-4 border-t border-white/10 space-y-3">
        <div className="flex items-center gap-2 rounded-xl bg-white/5 px-3 py-2.5 text-xs text-emerald-100/80">
          <Database className="h-4 w-4 text-[#10B981] shrink-0" />
          <span className="truncate">{roleInfo.descriptionAr}</span>
        </div>

        <button
          type="button"
          onClick={onLogout}
          className="w-full min-h-[44px] flex items-center justify-center gap-2 rounded-xl border border-white/15 hover:bg-white/10 text-sm text-white/90 transition-colors cursor-pointer"
        >
          <LogOut className="h-4 w-4" />
          <span>تسجيل الخروج</span>
        </button>
      </div>
    </div>
  );

  return (
    <>
      <aside className="hidden lg:block w-72 shrink-0 h-screen sticky top-0">
        {navContent}
      </aside>

      {mobileOpen ? (
        <div className="fixed inset-0 z-50 lg:hidden flex">
          <div className="w-72 max-w-[85vw] h-full shadow-2xl">{navContent}</div>
          <button
            type="button"
            aria-label="إغلاق الخلفية"
            onClick={onCloseMobile}
            className="flex-1 bg-black/50 backdrop-blur-xs"
          />
        </div>
      ) : null}
    </>
  );
}
