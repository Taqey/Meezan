/** [slug, Arabic, English, essential, words that mean it] */
type Leaf = readonly [slug: string, ar: string, en: string, essential: 0 | 1, words?: string];

export const categoryTree: readonly { slug: string; ar: string; en: string; items: readonly Leaf[] }[] = [
  { slug: 'food', ar: 'الأكل', en: 'Food', items: [
    ['supermarket', 'سوبر ماركت', 'Supermarket', 1, 'سوبرماركت ماركت بقالة'], ['produce', 'خضار وفاكهة', 'Fruit and veg', 1, 'خضار فاكهة'], ['meat', 'لحمة وفراخ', 'Meat and chicken', 1, 'لحمة فراخ'], ['bread', 'عيش', 'Bread', 1],
    ['coffee', 'قهوة', 'Coffee', 0, 'شاي'], ['eating-out', 'أكل برا', 'Eating out', 0, 'غدا عشا فطار مطعم'], ['delivery', 'دليفري', 'Delivery', 0, 'ديلفري']] },
  { slug: 'transport', ar: 'المواصلات', en: 'Transport', items: [['fuel', 'بنزين', 'Fuel', 1], ['public', 'مترو وأتوبيس', 'Metro and bus', 1, 'مترو أتوبيس ميكروباص'], ['taxi', 'تاكسي', 'Taxi', 1], ['car-care', 'صيانة العربية', 'Car repairs', 1, 'عربية']] },
  { slug: 'home', ar: 'البيت', en: 'Home', items: [['rent', 'إيجار', 'Rent', 1], ['cleaning', 'منظفات', 'Cleaning', 1], ['repairs', 'تصليحات', 'Repairs', 1], ['furniture', 'عفش وأجهزة', 'Furniture', 0]] },
  { slug: 'bills', ar: 'الفواتير', en: 'Bills', items: [['electricity', 'كهربا', 'Electricity', 1, 'كهرباء'], ['water', 'مية', 'Water', 1, 'مياه'], ['gas', 'غاز', 'Gas', 1], ['internet', 'نت', 'Internet', 1, 'انترنت'], ['phone', 'موبايل', 'Phone', 1, 'رصيد']] },
  { slug: 'health', ar: 'الصحة', en: 'Health', items: [['doctor', 'دكتور', 'Doctor', 1, 'كشف'], ['medicine', 'أدوية', 'Medicine', 1, 'دوا علاج'], ['tests', 'تحاليل', 'Lab tests', 1]] },
  { slug: 'clothes', ar: 'الهدوم', en: 'Clothes', items: [['clothing', 'هدوم', 'Clothing', 0, 'قميص بنطلون'], ['shoes', 'جزم', 'Shoes', 0, 'جزمة'], ['kids-clothes', 'هدوم أطفال', 'Kids’ clothes', 0]] },
  { slug: 'outings', ar: 'الخروجات', en: 'Going out', items: [['cafe', 'كافيه', 'Café', 0], ['cinema', 'سينما', 'Cinema', 0], ['club', 'نادي', 'Club', 0], ['travel', 'سفر', 'Travel', 0]] },
  { slug: 'family', ar: 'الأهل', en: 'Family', items: [['allowance', 'مصروف الأولاد', 'Kids’ allowance', 1], ['gifts', 'هدايا', 'Gifts', 0, 'هدية'], ['occasions', 'مناسبات', 'Occasions', 0], ['support', 'مساعدة', 'Helping out', 0]] },
  { slug: 'education', ar: 'التعليم', en: 'Education', items: [['school', 'مدرسة', 'School', 1], ['lessons', 'دروس', 'Private lessons', 1, 'درس'], ['books', 'كتب', 'Books', 1, 'كتاب'], ['courses', 'كورسات', 'Courses', 1]] },
  { slug: 'personal', ar: 'شخصي', en: 'Personal', items: [['barber', 'حلاق وكوافير', 'Haircut', 0, 'حلاق كوافير'], ['care', 'عناية شخصية', 'Personal care', 0, 'شامبو عطر'], ['smoking', 'سجاير', 'Cigarettes', 0, 'سيجارة']] },
  { slug: 'other', ar: 'حاجة تانية', en: 'Something else', items: [['misc', 'حاجة تانية', 'Something else', 0]] },
];
