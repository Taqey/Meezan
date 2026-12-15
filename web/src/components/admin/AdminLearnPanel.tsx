'use client';

import React from 'react';
import type { LearnRow } from './types';

export function AdminLearnPanel({
  newLesson,
  setNewLesson,
  busyOp,
  onCreateLesson,
  learnRows,
}: {
  newLesson: {
    slug: string;
    trackKey: string;
    trackTitleAr: string;
    trackOrder: number;
    lessonOrder: number;
    titleAr: string;
    summaryAr: string;
    contentMarkdown: string;
  };
  setNewLesson: React.Dispatch<
    React.SetStateAction<{
      slug: string;
      trackKey: string;
      trackTitleAr: string;
      trackOrder: number;
      lessonOrder: number;
      titleAr: string;
      summaryAr: string;
      contentMarkdown: string;
    }>
  >;
  busyOp: string | null;
  onCreateLesson: (e: React.FormEvent) => void;
  learnRows: LearnRow[];
}) {
  return (
    <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
      <h1 className="text-xl font-extrabold mb-4">إدارة دروس الأكاديمية</h1>
      <form onSubmit={onCreateLesson} className="grid grid-cols-1 sm:grid-cols-2 gap-3 mb-6">
        <input required value={newLesson.slug} onChange={(e) => setNewLesson({ ...newLesson, slug: e.target.value })} placeholder="slug (مثال: cash-flow-lesson)" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
        <input required value={newLesson.titleAr} onChange={(e) => setNewLesson({ ...newLesson, titleAr: e.target.value })} placeholder="عنوان الدرس" className="px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
        <input required value={newLesson.summaryAr} onChange={(e) => setNewLesson({ ...newLesson, summaryAr: e.target.value })} placeholder="ملخص الدرس" className="sm:col-span-2 px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
        <textarea required rows={3} value={newLesson.contentMarkdown} onChange={(e) => setNewLesson({ ...newLesson, contentMarkdown: e.target.value })} placeholder="نقاط الدرس (سطر لكل نقطة)" className="sm:col-span-2 px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
        <button type="submit" disabled={busyOp === 'create-lesson'} className="sm:col-span-2 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold cursor-pointer">
          إضافة درس جديد
        </button>
      </form>
      <div className="flex flex-col gap-2">
        {learnRows.map((l) => (
          <div key={l.id} className="p-3 rounded-xl bg-[var(--bg)] border border-[var(--border)] flex justify-between">
            <strong>{l.titleAr}</strong>
            <span className="num-ltr text-[12px] text-[var(--ink-muted)]">{l.slug}</span>
          </div>
        ))}
      </div>
    </div>
  );
}
