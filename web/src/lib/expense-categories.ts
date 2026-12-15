export type ExpenseCategory =
  | 'food'
  | 'bills'
  | 'transport'
  | 'shopping'
  | 'health'
  | 'entertainment'
  | 'education'
  | 'other';

export type BudgetType = 'essential' | 'wants';

export interface ExpenseSubcategoryDef {
  id: string;
  labelAr: string;
  budgetType: BudgetType;
}

export interface ExpenseCategoryDef {
  labelAr: string;
  color: string;
  defaultBudgetType: BudgetType;
  subcategories: ReadonlyArray<ExpenseSubcategoryDef>;
}

export const EXPENSE_CATEGORIES: Record<ExpenseCategory, ExpenseCategoryDef> = {
  food: {
    labelAr: 'أكل ومشروبات',
    color: '#10b981',
    defaultBudgetType: 'essential',
    subcategories: [
      { id: 'supermarket', labelAr: 'سوبر ماركت وبقالة', budgetType: 'essential' },
      { id: 'meat', labelAr: 'لحوم', budgetType: 'essential' },
      { id: 'poultry', labelAr: 'دواجن', budgetType: 'essential' },
      { id: 'fish', labelAr: 'أسماك', budgetType: 'essential' },
      { id: 'vegetables', labelAr: 'خضار', budgetType: 'essential' },
      { id: 'fruit', labelAr: 'فاكهة', budgetType: 'essential' },
      { id: 'bakery', labelAr: 'مخبوزات وعيش', budgetType: 'essential' },
      { id: 'dairy', labelAr: 'ألبان وأجبان', budgetType: 'essential' },
      { id: 'restaurants', labelAr: 'مطاعم وديليفري', budgetType: 'wants' },
      { id: 'coffee_drinks', labelAr: 'قهوة وكافيه', budgetType: 'wants' },
    ],
  },
  bills: {
    labelAr: 'فواتير وسكن',
    color: '#0ea5e9',
    defaultBudgetType: 'essential',
    subcategories: [
      { id: 'rent', labelAr: 'إيجار', budgetType: 'essential' },
      { id: 'electricity', labelAr: 'فاتورة كهرباء', budgetType: 'essential' },
      { id: 'gas', labelAr: 'فاتورة غاز', budgetType: 'essential' },
      { id: 'water', labelAr: 'فاتورة مياه', budgetType: 'essential' },
      { id: 'internet', labelAr: 'فاتورة نت', budgetType: 'essential' },
      { id: 'mobile', labelAr: 'باقة موبايل', budgetType: 'essential' },
      { id: 'maintenance', labelAr: 'صيانة عقار', budgetType: 'essential' },
      { id: 'subscriptions', labelAr: 'اشتراكات', budgetType: 'wants' },
    ],
  },
  transport: {
    labelAr: 'مواصلات وسيارة',
    color: '#3b82f6',
    defaultBudgetType: 'essential',
    subcategories: [
      { id: 'fuel', labelAr: 'بنزين / غاز العربية', budgetType: 'essential' },
      { id: 'public_transit', labelAr: 'مواصلات عامة', budgetType: 'essential' },
      { id: 'ride_hailing', labelAr: 'أوبر وتاكسي', budgetType: 'wants' },
      { id: 'car_maintenance', labelAr: 'صيانة وغسيل سيارة', budgetType: 'essential' },
      { id: 'parking_tolls', labelAr: 'جراج وكارتة', budgetType: 'essential' },
    ],
  },
  shopping: {
    labelAr: 'تسوق ومشتريات',
    color: '#8b5cf6',
    defaultBudgetType: 'wants',
    subcategories: [
      { id: 'clothes', labelAr: 'هدوم وملابس', budgetType: 'wants' },
      { id: 'shoes_bags', labelAr: 'أحذية وشنط', budgetType: 'wants' },
      { id: 'electronics', labelAr: 'إلكترونيات', budgetType: 'wants' },
      { id: 'home_supplies', labelAr: 'مستلزمات بيت', budgetType: 'essential' },
      { id: 'personal_care', labelAr: 'عناية شخصية', budgetType: 'essential' },
      { id: 'gifts', labelAr: 'هدايا', budgetType: 'wants' },
    ],
  },
  health: {
    labelAr: 'صحة وعلاج',
    color: '#ef4444',
    defaultBudgetType: 'essential',
    subcategories: [
      { id: 'pharmacy', labelAr: 'صيدلية وأدوية', budgetType: 'essential' },
      { id: 'doctor', labelAr: 'كشف دكتور', budgetType: 'essential' },
      { id: 'labs_scans', labelAr: 'تحاليل وأشعة', budgetType: 'essential' },
      { id: 'dental_optical', labelAr: 'أسنان ونظارات', budgetType: 'essential' },
      { id: 'gym_sports', labelAr: 'جيم ورياضة', budgetType: 'wants' },
    ],
  },
  entertainment: {
    labelAr: 'خروجات وترفيه',
    color: '#f59e0b',
    defaultBudgetType: 'wants',
    subcategories: [
      { id: 'hangouts', labelAr: 'خروجات وتجمعات', budgetType: 'wants' },
      { id: 'cinema_events', labelAr: 'سينما وحفلات', budgetType: 'wants' },
      { id: 'travel', labelAr: 'سفر ومصيف', budgetType: 'wants' },
      { id: 'games_streaming', labelAr: 'ألعاب ومنصات', budgetType: 'wants' },
    ],
  },
  education: {
    labelAr: 'تعليم وتطوير',
    color: '#14b8a6',
    defaultBudgetType: 'essential',
    subcategories: [
      { id: 'courses', labelAr: 'كورسات وتدريب', budgetType: 'essential' },
      { id: 'books', labelAr: 'كتب وأدوات', budgetType: 'essential' },
      { id: 'tuition', labelAr: 'مصاريف دراسة', budgetType: 'essential' },
    ],
  },
  other: {
    labelAr: 'أخرى',
    color: '#64748b',
    defaultBudgetType: 'wants',
    subcategories: [
      { id: 'charity', labelAr: 'صدقة وتبرعات', budgetType: 'wants' },
      { id: 'family_support', labelAr: 'مساعدة أسرية', budgetType: 'essential' },
      { id: 'misc', labelAr: 'مصروفات متنوعة', budgetType: 'wants' },
    ],
  },
};

export function resolveExpenseBudgetType(category: ExpenseCategory, subcategoryId?: string): BudgetType {
  const cat = EXPENSE_CATEGORIES[category];
  if (subcategoryId) {
    const sub = cat.subcategories.find((s) => s.id === subcategoryId);
    if (sub) return sub.budgetType;
  }
  return cat.defaultBudgetType;
}

export function resolveSubcategoryLabel(category: ExpenseCategory, subcategoryId?: string): string | null {
  if (!subcategoryId) return null;
  const sub = EXPENSE_CATEGORIES[category]?.subcategories.find((s) => s.id === subcategoryId);
  return sub ? sub.labelAr : null;
}
