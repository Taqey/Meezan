'use client';

import React, { useState } from 'react';
import { Plus, Sparkles } from 'lucide-react';
import {
  EXPENSE_CATEGORIES,
  type ExpenseCategory,
  type ExpenseEntry,
} from '@/lib/expense-tracker-engine';

interface ExpenseQuickAddFormProps {
  hasEntries: boolean;
  onAddExpense: (entry: Omit<ExpenseEntry, 'id'>) => void;
  onLoadSample: () => void;
}

const PRESET_AMOUNTS = [50, 150, 300, 500, 1000];

export function ExpenseQuickAddForm({
  hasEntries,
  onAddExpense,
  onLoadSample,
}: ExpenseQuickAddFormProps) {
  const [amount, setAmount] = useState('250');
  const [category, setCategory] = useState<ExpenseCategory>('food');
  const [subcategory, setSubcategory] = useState<string>(EXPENSE_CATEGORIES.food.subcategories[0].id);
  const [date, setDate] = useState(() => new Date().toISOString().slice(0, 10));
  const [note, setNote] = useState('');

  const activeCategoryDef = EXPENSE_CATEGORIES[category];
  const activeSubDef =
    activeCategoryDef.subcategories.find((s) => s.id === subcategory) ??
    activeCategoryDef.subcategories[0];

  const handleSelectCategory = (nextCategory: ExpenseCategory) => {
    setCategory(nextCategory);
    setSubcategory(EXPENSE_CATEGORIES[nextCategory].subcategories[0].id);
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    const numeric = Number(amount);
    if (!Number.isFinite(numeric) || numeric <= 0) return;
    onAddExpense({
      date,
      amountEgp: Math.round(numeric),
      category,
      subcategory: activeSubDef.id,
      note: note.trim() || activeSubDef.labelAr,
    });
    setNote('');
  };

  return (
    <section className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 flex flex-col gap-3.5">
      <div className="flex items-center justify-between gap-2">
        <strong className="text-[15px] font-extrabold text-[var(--ink)]">تسجيل مصروف يومي بالتفصيل</strong>
        {!hasEntries && (
          <button
            type="button"
            onClick={onLoadSample}
            className="inline-flex items-center gap-1 px-3 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] text-[11.5px] font-bold cursor-pointer"
          >
            <Sparkles className="w-3.5 h-3.5" />
            <span>جرّب بيانات توضيحية</span>
          </button>
        )}
      </div>

      <form onSubmit={handleSubmit} className="flex flex-col gap-3">
        <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
          <div>
            <label className="block text-[12px] font-bold mb-1">المبلغ (EGP)</label>
            <input
              type="number"
              min="1"
              step="1"
              required
              value={amount}
              onChange={(e) => setAmount(e.target.value)}
              className="num-ltr w-full px-3 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[14px] font-bold"
            />
          </div>
          <div>
            <label className="block text-[12px] font-bold mb-1">التاريخ</label>
            <input
              type="date"
              required
              value={date}
              onChange={(e) => setDate(e.target.value)}
              className="num-ltr w-full px-3 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[13.5px]"
            />
          </div>
        </div>

        {/* Quick Amount Chips */}
        <div className="flex flex-wrap gap-1.5">
          {PRESET_AMOUNTS.map((val) => (
            <button
              key={val}
              type="button"
              onClick={() => setAmount(String(val))}
              className={`num-ltr px-2.5 py-1 rounded-lg text-[11.5px] font-bold border cursor-pointer ${
                Number(amount) === val
                  ? 'border-[var(--accent)] bg-[var(--accent-soft)] text-[var(--accent)]'
                  : 'border-[var(--border)] bg-[var(--bg)] text-[var(--ink-secondary)]'
              }`}
            >
              {val}
            </button>
          ))}
        </div>

        {/* Main Category Chips */}
        <div>
          <span className="block text-[11.5px] font-bold text-[var(--ink-muted)] mb-1.5">الفئة الرئيسية</span>
          <div className="flex flex-wrap gap-1.5">
            {(Object.keys(EXPENSE_CATEGORIES) as ExpenseCategory[]).map((key) => {
              const cat = EXPENSE_CATEGORIES[key];
              const active = category === key;
              return (
                <button
                  key={key}
                  type="button"
                  onClick={() => handleSelectCategory(key)}
                  className={`inline-flex items-center gap-1.5 px-2.5 py-1.5 rounded-xl text-[11.5px] font-bold border cursor-pointer transition-colors ${
                    active
                      ? 'border-[var(--accent)] bg-[var(--accent-soft)] text-[var(--ink)]'
                      : 'border-[var(--border)] bg-[var(--bg)] text-[var(--ink-secondary)]'
                  }`}
                >
                  <i className="w-2 h-2 rounded-full shrink-0" style={{ backgroundColor: cat.color }} />
                  <span>{cat.labelAr}</span>
                </button>
              );
            })}
          </div>
        </div>

        {/* Subcategory Chips */}
        <div className="p-3 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex flex-col gap-2">
          <div className="flex items-center justify-between gap-2 text-[11.5px]">
            <span className="font-bold text-[var(--ink-secondary)]">
              التفصيل داخل «{activeCategoryDef.labelAr}»
            </span>
            <span
              className={`px-2 py-0.5 rounded-full text-[10.5px] font-extrabold ${
                activeSubDef.budgetType === 'essential'
                  ? 'bg-[var(--good-soft)] text-[var(--good)]'
                  : 'bg-[var(--warn-soft)] text-[var(--warn)]'
              }`}
            >
              {activeSubDef.budgetType === 'essential' ? 'أساسيات' : 'ترفيه / متغير'}
            </span>
          </div>
          <div className="flex flex-wrap gap-1.5">
            {activeCategoryDef.subcategories.map((sub) => {
              const selected = activeSubDef.id === sub.id;
              return (
                <button
                  key={sub.id}
                  type="button"
                  onClick={() => setSubcategory(sub.id)}
                  className={`px-2.5 py-1 rounded-lg text-[11.5px] font-bold border cursor-pointer transition-colors ${
                    selected
                      ? 'border-[var(--accent)] bg-[var(--accent)] text-[var(--accent-fg)]'
                      : 'border-[var(--border)] bg-[var(--surface)] text-[var(--ink-secondary)] hover:text-[var(--ink)]'
                  }`}
                >
                  {sub.labelAr}
                </button>
              );
            })}
          </div>
        </div>

        <div className="flex flex-col sm:flex-row gap-2">
          <input
            type="text"
            value={note}
            onChange={(e) => setNote(e.target.value)}
            placeholder={`ملاحظة (اختياري، الافتراضي: ${activeSubDef.labelAr})`}
            className="flex-1 px-3 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[13.5px]"
          />
          <button
            type="submit"
            className="inline-flex items-center justify-center gap-1.5 px-5 py-2.5 rounded-xl bg-[var(--accent)] text-[var(--accent-fg)] text-[13.5px] font-bold cursor-pointer shrink-0"
          >
            <Plus className="w-4 h-4" />
            <span>إضافة المصروف</span>
          </button>
        </div>
      </form>
    </section>
  );
}
