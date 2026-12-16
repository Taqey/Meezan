'use client';

import React from 'react';
import { SortMenu } from '@/components/MarketControls';

type FundSortField = 'return1Y' | 'dailyChange' | 'price' | 'name';

interface FundSortMenuProps {
  field: FundSortField;
  dir: 'asc' | 'desc';
  onChangeField: (field: FundSortField) => void;
  onToggleDir: () => void;
}

const FUND_SORT_OPTIONS: Array<{ value: FundSortField; label: string }> = [
  { value: 'return1Y', label: 'عائد العام الحالي' },
  { value: 'dailyChange', label: 'التغير اليومي %' },
  { value: 'price', label: 'سعر الوثيقة' },
  { value: 'name', label: 'الاسم' },
];

/** Custom animated sort selector replacing the native <select> in the funds toolbar. */
export function FundSortMenu({ field, dir, onChangeField, onToggleDir }: FundSortMenuProps) {
  return (
    <SortMenu
      field={field}
      dir={dir}
      options={FUND_SORT_OPTIONS}
      onChangeField={onChangeField}
      onToggleDir={onToggleDir}
    />
  );
}
