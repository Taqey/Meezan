'use client';

import Link from 'next/link';
import {
  Activity,
  BookOpen,
  Layers,
  LogOut,
  PiggyBank,
  SlidersHorizontal,
} from 'lucide-react';
import { BrandMark } from '@/components/BrandMark';
import type { AdminTab } from '@/components/admin/admin-utils';

const ADMIN_TABS = [
  { id: 'ops', label: 'العمليات والسكرابرز', icon: Activity },
  { id: 'stocks', label: 'إدارة الأسهم + PEG', icon: Layers },
  { id: 'funds', label: 'إدارة الصناديق', icon: PiggyBank },
  { id: 'settings', label: 'الثوابت والإعدادات', icon: SlidersHorizontal },
  { id: 'learn', label: 'دروس الأكاديمية', icon: BookOpen },
] as const;

interface AdminSidebarProps {
  tab: AdminTab;
  onSelectTab: (tab: AdminTab) => void;
  onLogout: () => void;
}

export function AdminSidebar({ tab, onSelectTab, onLogout }: AdminSidebarProps) {
  return (
    <aside className="lg:w-72 shrink-0 bg-[#0b1320] text-[#e2e8f0] p-5 flex flex-col justify-between border-b lg:border-b-0 lg:border-l border-white/10">
      <div>
        <div className="pb-4 mb-4 border-b border-white/10 flex items-center justify-between lg:block">
          <BrandMark />
          <span className="inline-block text-[11px] text-[#34d399] font-extrabold lg:mt-2 px-2.5 py-0.5 rounded-full bg-[#10b981]/15">
            مركز العمليات والتحكم
          </span>
        </div>

        <nav className="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-1 gap-1.5">
          {ADMIN_TABS.map((item) => {
            const Icon = item.icon;
            const active = tab === item.id;
            return (
              <button
                key={item.id}
                type="button"
                onClick={() => onSelectTab(item.id)}
                className={`flex items-center gap-2.5 px-3 py-2.5 rounded-xl text-[13px] font-bold text-start cursor-pointer transition-colors ${
                  active ? 'bg-[#10b981]/20 text-[#34d399]' : 'text-[#cbd5e1] hover:bg-white/[0.06]'
                }`}
              >
                <Icon className="w-4 h-4 shrink-0" />
                <span className="truncate">{item.label}</span>
              </button>
            );
          })}
        </nav>
      </div>

      <div className="pt-4 mt-4 border-t border-white/10 flex flex-row lg:flex-col items-center lg:items-stretch justify-between gap-2">
        <Link href="/" className="px-3 py-2 rounded-xl text-[12.5px] text-[#94a3b8] no-underline hover:text-white">
          العودة للموقع العام
        </Link>
        <button
          type="button"
          onClick={onLogout}
          className="flex items-center gap-2 px-3 py-2 rounded-xl text-[12.5px] text-[#f87171] hover:bg-red-500/10 cursor-pointer"
        >
          <LogOut className="w-4 h-4" />
          <span>تسجيل الخروج</span>
        </button>
      </div>
    </aside>
  );
}
