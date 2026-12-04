import React from 'react';

function Bone({ className = '' }: { className?: string }) {
  return <div className={`rounded-xl bg-[var(--surface-subtle)] animate-pulse ${className}`} />;
}

export function PageSkeleton() {
  return (
    <div className="max-w-7xl mx-auto px-4 sm:px-6 py-8 sm:py-10 flex flex-col gap-6" dir="rtl">
      <div className="flex flex-col gap-3">
        <Bone className="h-9 w-56 sm:w-72" />
        <Bone className="h-4 w-80 max-w-full" />
      </div>

      <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
        {[0, 1, 2].map((i) => (
          <div key={i} className="rounded-2xl bg-[var(--surface)] border border-[var(--border)] p-5 flex flex-col gap-3">
            <Bone className="h-4 w-24" />
            <Bone className="h-8 w-36" />
            <Bone className="h-3 w-full" />
          </div>
        ))}
      </div>

      <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 flex flex-col gap-4">
        <Bone className="h-6 w-44" />
        <Bone className="h-44 w-full rounded-2xl" />
      </div>
    </div>
  );
}

export function TablePageSkeleton() {
  return (
    <div className="max-w-7xl mx-auto px-4 sm:px-6 py-8 sm:py-10 flex flex-col gap-5" dir="rtl">
      <div className="flex flex-col gap-2.5">
        <Bone className="h-9 w-52 sm:w-64" />
        <Bone className="h-4 w-96 max-w-full" />
      </div>

      <div className="flex flex-wrap items-center gap-2.5">
        <Bone className="h-10 w-28 rounded-xl" />
        <Bone className="h-10 w-28 rounded-xl" />
        <Bone className="h-10 w-28 rounded-xl" />
        <Bone className="h-10 w-60 rounded-xl" />
      </div>

      <div className="rounded-2xl bg-[var(--surface)] border border-[var(--border)] overflow-hidden">
        <div className="bg-[var(--surface-subtle)] border-b border-[var(--border)] px-4 py-3 flex items-center justify-between gap-4">
          <Bone className="h-4 w-16" />
          <Bone className="h-4 w-40" />
          <Bone className="h-4 w-20 hidden sm:block" />
          <Bone className="h-4 w-20" />
          <Bone className="h-4 w-20" />
        </div>
        <div className="divide-y divide-[var(--border)]">
          {[0, 1, 2, 3, 4, 5, 6].map((i) => (
            <div key={i} className="px-4 py-3.5 flex items-center justify-between gap-3">
              <div className="flex items-center gap-3 min-w-0 flex-1">
                <Bone className="w-9 h-9 rounded-xl shrink-0" />
                <div className="flex flex-col gap-1.5 flex-1">
                  <Bone className="h-4 w-44 max-w-full" />
                  <Bone className="h-3 w-28" />
                </div>
              </div>
              <Bone className="h-6 w-16 rounded-full shrink-0" />
              <Bone className="h-5 w-16 shrink-0" />
            </div>
          ))}
        </div>
      </div>
    </div>
  );
}

export function DetailPageSkeleton() {
  return (
    <div className="max-w-7xl mx-auto px-4 sm:px-6 py-8 flex flex-col gap-6" dir="rtl">
      <Bone className="h-5 w-36" />

      <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 sm:p-8 flex flex-col gap-6">
        <div className="flex flex-wrap items-center justify-between gap-4">
          <div className="flex items-center gap-4">
            <Bone className="w-14 h-14 rounded-2xl shrink-0" />
            <div className="flex flex-col gap-2">
              <Bone className="h-7 w-56 sm:w-72" />
              <Bone className="h-4 w-40" />
            </div>
          </div>
          <Bone className="h-16 w-36 rounded-2xl" />
        </div>

        <div className="grid grid-cols-2 sm:grid-cols-4 gap-3">
          {[0, 1, 2, 3].map((i) => (
            <div key={i} className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex flex-col gap-2">
              <Bone className="h-3.5 w-20" />
              <Bone className="h-6 w-24" />
            </div>
          ))}
        </div>
      </div>

      <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 sm:p-8 flex flex-col gap-4">
        <div className="flex flex-wrap items-center justify-between gap-3">
          <Bone className="h-6 w-44" />
          <Bone className="h-9 w-64 rounded-xl" />
        </div>
        <Bone className="h-60 w-full rounded-2xl" />
      </div>

      <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 sm:p-8 flex flex-col gap-3">
        <Bone className="h-6 w-48" />
        <Bone className="h-4 w-full" />
        <Bone className="h-4 w-11/12" />
        <Bone className="h-4 w-4/5" />
      </div>
    </div>
  );
}
