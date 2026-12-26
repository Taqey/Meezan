'use client';

import React, { useEffect, useState } from 'react';
import { Eye, Menu } from 'lucide-react';
import { Spinner } from '@/components/ui/Spinner';
import {
  ADMIN_ROLE_CATALOG,
  type AdminRoleName,
  type AdminSectionId,
} from '../api/adminTypes';
import { useAdminSession } from '../hooks/useAdminSession';
import { AdminLoginGate } from './AdminLoginGate';
import { AdminOverviewView } from './AdminOverviewView';
import { AdminReferenceView } from './AdminReferenceView';
import { AdminScrapingLogsView } from './AdminScrapingLogsView';
import { AdminSidebar } from './AdminSidebar';
import { AdminSupportView } from './AdminSupportView';
import { AdminUsersView } from './AdminUsersView';

const ALL_ROLES: AdminRoleName[] = [
  'SuperAdmin',
  'MarketOps',
  'SupportCRM',
  'ContentEditor',
  'Analyst',
];

export function AdminDashboard() {
  const session = useAdminSession();
  const [activeSection, setActiveSection] = useState<AdminSectionId>('overview');
  const [mobileMenuOpen, setMobileMenuOpen] = useState(false);

  // If role preview changes and current section is no longer permitted, fall back to overview
  useEffect(() => {
    if (!session.visibleSections.includes(activeSection)) {
      setActiveSection('overview');
    }
  }, [activeSection, session.visibleSections]);

  if (session.loading && !session.authenticated && !session.isDemoPreview) {
    return (
      <div className="min-h-screen bg-[#06281E] flex flex-col items-center justify-center gap-3 text-white">
        <Spinner size={36} />
        <span className="text-sm text-emerald-100">جاري التحقق من صلاحيات الإدارة...</span>
      </div>
    );
  }

  if (!session.authenticated && !session.isDemoPreview) {
    return (
      <AdminLoginGate
        loading={session.loading}
        error={session.error}
        onLogin={session.login}
        onDemoPreview={session.enterDemoPreview}
      />
    );
  }

  return (
    <div dir="rtl" className="min-h-screen bg-[#F8FAFC] text-[#06150F] flex">
      <AdminSidebar
        activeSection={activeSection}
        visibleSections={session.visibleSections}
        activeRole={session.activeRole}
        isDemoPreview={session.isDemoPreview}
        mobileOpen={mobileMenuOpen}
        onSelectSection={setActiveSection}
        onCloseMobile={() => setMobileMenuOpen(false)}
        onLogout={session.logout}
      />

      <div className="flex-1 min-w-0 flex flex-col">
        {/* Top bar */}
        <header className="sticky top-0 z-30 bg-white/95 backdrop-blur-xs border-b border-slate-200 px-4 sm:px-6 py-3 flex flex-wrap items-center justify-between gap-3">
          <div className="flex items-center gap-3">
            <button
              type="button"
              aria-label="فتح القائمة"
              onClick={() => setMobileMenuOpen(true)}
              className="lg:hidden h-10 w-10 rounded-xl border border-slate-200 flex items-center justify-center text-slate-700 hover:bg-slate-50 cursor-pointer"
            >
              <Menu className="h-5 w-5" />
            </button>
            <div className="text-sm font-bold text-[#06281E]">
              لوحة إدارة ميزان
            </div>
          </div>

          {session.canSwitchPreviewRole ? (
            <div className="flex items-center gap-2">
              <Eye className="h-4 w-4 text-emerald-600 shrink-0" />
              <label htmlFor="role-preview-select" className="text-xs font-semibold text-slate-600">
                معاينة دور:
              </label>
              <select
                id="role-preview-select"
                value={session.activeRole}
                onChange={(e) =>
                  session.setPreviewRole(e.target.value as AdminRoleName)
                }
                className="min-h-[38px] rounded-lg border border-slate-300 bg-slate-50 px-2.5 text-xs font-bold text-[#06281E]"
              >
                {ALL_ROLES.map((role) => (
                  <option key={role} value={role}>
                    {ADMIN_ROLE_CATALOG[role].labelAr} ({role})
                  </option>
                ))}
              </select>
            </div>
          ) : (
            <span className="inline-flex items-center rounded-full bg-emerald-50 border border-emerald-200 px-3 py-1 text-xs font-bold text-emerald-800">
              {ADMIN_ROLE_CATALOG[session.activeRole].labelAr}
            </span>
          )}
        </header>

        <main className="flex-1 p-4 sm:p-6 lg:p-8 max-w-7xl w-full mx-auto">
          {activeSection === 'overview' ? (
            <AdminOverviewView
              activeRole={session.activeRole}
              isDemoPreview={session.isDemoPreview}
              hasPermission={session.hasPermission}
              onNavigate={setActiveSection}
            />
          ) : null}

          {activeSection === 'scraping' ? (
            <AdminScrapingLogsView
              isDemoPreview={session.isDemoPreview}
              hasPermission={session.hasPermission}
            />
          ) : null}

          {activeSection === 'users' ? (
            <AdminUsersView
              isDemoPreview={session.isDemoPreview}
              hasPermission={session.hasPermission}
            />
          ) : null}

          {activeSection === 'support' ? (
            <AdminSupportView
              isDemoPreview={session.isDemoPreview}
              hasPermission={session.hasPermission}
            />
          ) : null}

          {activeSection === 'reference' ? (
            <AdminReferenceView
              isDemoPreview={session.isDemoPreview}
              hasPermission={session.hasPermission}
            />
          ) : null}
        </main>
      </div>
    </div>
  );
}
