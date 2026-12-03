import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import {
  LucideAngularModule,
  Calculator,
  Building2,
  UserCheck,
  ShieldCheck,
  ArrowLeft,
  CheckCircle2,
  Sparkles
} from 'lucide-angular';

export type DecisionTab = 'financing' | 'realestate' | 'persona';

export interface SavedPersona {
  title: string;
  subtitle: string;
  cashPct: number;
  fundsPct: number;
  stocksPct: number;
  shariahStrict: boolean;
  updatedAt: string;
}

const PERSONA_STORAGE_KEY = 'meezan_persona';

@Component({
  selector: 'app-decisions-hub',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, LucideAngularModule],
  templateUrl: './decisions-hub.component.html',
  styleUrl: './decisions-hub.component.css',
})
export class DecisionsHubComponent implements OnInit {
  readonly CalculatorIcon = Calculator;
  readonly BuildingIcon = Building2;
  readonly UserCheckIcon = UserCheck;
  readonly ShieldCheckIcon = ShieldCheck;
  readonly ArrowLeftIcon = ArrowLeft;
  readonly CheckIcon = CheckCircle2;
  readonly SparklesIcon = Sparkles;

  activeTab: DecisionTab = 'financing';

  // Tab 1: Financing Calculator (Cash vs Installment vs Murabaha vs Loan)
  assetPrice = 100000;
  downPaymentPct = 20;
  months = 24;
  annualRatePct = 22;
  altReturnPct = 20;
  shariahOnly = true;

  // Tab 2: Real Estate Calculator (Rent vs Buy Cash vs Installment)
  propertyPrice = 3000000;
  monthlyRent = 15000;
  rentGrowthPct = 10;
  propDownPct = 20;
  propYears = 7;
  propRatePct = 18;
  propAppreciationPct = 15;
  investReturnPct = 20;

  // Tab 3: Financial Persona Builder
  savingsBand: 'low' | 'medium' | 'high' = 'medium';
  hasEmergencyFund: 'yes' | 'building' | 'no' = 'building';
  horizon: 'short' | 'medium' | 'long' = 'medium';
  riskLevel: 'conservative' | 'balanced' | 'growth' = 'balanced';
  personaShariahStrict = true;
  personaSavedNotice = false;

  constructor(private readonly route: ActivatedRoute) {}

  ngOnInit(): void {
    this.route.queryParamMap.subscribe((params) => {
      const tab = params.get('tab');
      if (tab === 'financing' || tab === 'realestate' || tab === 'persona') {
        this.activeTab = tab;
      }
    });
  }

  setTab(tab: DecisionTab): void {
    this.activeTab = tab;
  }

  // ---- Financing Computations ----
  get downPaymentAmount(): number {
    return Math.max(0, this.assetPrice) * (Math.min(100, Math.max(0, this.downPaymentPct)) / 100);
  }

  get financedPrincipal(): number {
    return Math.max(0, this.assetPrice - this.downPaymentAmount);
  }

  get totalFinancingCost(): number {
    const years = Math.max(1, this.months) / 12;
    return this.financedPrincipal * (Math.max(0, this.annualRatePct) / 100) * years;
  }

  get totalInstallmentPaid(): number {
    return this.assetPrice + this.totalFinancingCost;
  }

  get monthlyInstallment(): number {
    const m = Math.max(1, this.months);
    return (this.financedPrincipal + this.totalFinancingCost) / m;
  }

  get opportunityGainOnCash(): number {
    const years = Math.max(1, this.months) / 12;
    // Average invested balance while paying installments over the term (~55% of principal)
    return this.financedPrincipal * 0.55 * (Math.max(0, this.altReturnPct) / 100) * years;
  }

  get netInstallmentAdvantage(): number {
    return this.opportunityGainOnCash - this.totalFinancingCost;
  }

  get financingVerdict(): { title: string; badge: string; tone: 'good' | 'warn'; detail: string } {
    if (this.netInstallmentAdvantage > 0) {
      return {
        title: this.shariahOnly ? 'المرابحة أو التقسيط المباشر أنسب مالياً' : 'التقسيط أنسب من الكاش رقمياً',
        badge: this.shariahOnly ? 'مرابحة بسلعة محددة' : 'أفضلية تقسيط',
        tone: 'good',
        detail: this.shariahOnly
          ? 'العائد الاستثماري المتوقع على السيولة المحتفظ بها يفوق تكلفة التمويل. تأكد من أن العقد بيع مرابحة لسلعة محددة بهامش ربح معلوم وليس قرضاً نقدياً بفائدة.'
          : 'العائد البديل على الكاش يغطي تكلفة التمويل ويحقق فائضاً صافياً.'
      };
    }
    return {
      title: 'الدفع كاش أوفر مالياً لك',
      badge: 'أفضلية الكاش',
      tone: 'warn',
      detail: 'تكلفة التمويل أعلى من العائد البديل المتوقع لاستثمار السيولة. الدفع كاش يوفر عليك فارق التكلفة بالكامل، بشرط عدم المساس بصندوق الطوارئ.'
    };
  }

  // ---- Real Estate Computations ----
  get propDownAmount(): number {
    return Math.max(0, this.propertyPrice) * (Math.min(100, Math.max(0, this.propDownPct)) / 100);
  }

  get propMonthlyInstallment(): number {
    const principal = Math.max(0, this.propertyPrice - this.propDownAmount);
    const years = Math.max(1, this.propYears);
    const totalCost = principal * (Math.max(0, this.propRatePct) / 100) * years;
    return (principal + totalCost) / (years * 12);
  }

  get propTotalInstallmentPaid(): number {
    return this.propDownAmount + this.propMonthlyInstallment * Math.max(1, this.propYears) * 12;
  }

  get totalCumulativeRent(): number {
    const years = Math.max(1, this.propYears);
    const growth = Math.max(0, this.rentGrowthPct) / 100;
    let total = 0;
    let annualRent = Math.max(0, this.monthlyRent) * 12;
    for (let y = 0; y < years; y++) {
      total += annualRent;
      annualRent *= 1 + growth;
    }
    return total;
  }

  get futurePropertyValue(): number {
    const years = Math.max(1, this.propYears);
    const app = Math.max(0, this.propAppreciationPct) / 100;
    return Math.max(0, this.propertyPrice) * Math.pow(1 + app, years);
  }

  get rentInvestedPortfolioValue(): number {
    const years = Math.max(1, this.propYears);
    const r = Math.max(0, this.investReturnPct) / 100;
    let portfolio = this.propDownAmount;
    let annualRent = Math.max(0, this.monthlyRent) * 12;
    const annualInstallment = this.propMonthlyInstallment * 12;
    const growth = Math.max(0, this.rentGrowthPct) / 100;
    for (let y = 0; y < years; y++) {
      const diff = Math.max(0, annualInstallment - annualRent);
      portfolio = (portfolio + diff) * (1 + r);
      annualRent *= 1 + growth;
    }
    return portfolio;
  }

  get buyInstallmentNetWealth(): number {
    return this.futurePropertyValue - (this.propTotalInstallmentPaid - this.propertyPrice);
  }

  get realEstateVerdict(): { title: string; summary: string } {
    if (this.futurePropertyValue >= this.rentInvestedPortfolioValue) {
      return {
        title: 'التملك (كاش أو تقسيط منضبط) يتفوق على المدى الزمني المختار',
        summary: 'قيمة العقار المتوقعة في نهاية المدة تفوق المحفظة الاستثمارية الناتجة عن الإيجار واستثمار الفارق، مع تحوّط حقيقي ضد تضخم الإيجار.'
      };
    }
    return {
      title: 'الإيجار + استثمار الفارق يحقق مرونة وثروة أعلى رقمياً',
      summary: 'إذا التزمت فعلياً باستثمار المقدم وفارق القسط بعائد منضبط، ستتفوق السيولة الاستثمارية على نمو قيمة العقار مع الحفاظ على حرية الحركة.'
    };
  }

  // ---- Persona Computations ----
  get computedPersona(): SavedPersona {
    let cashPct = 25;
    let fundsPct = 45;
    let stocksPct = 30;

    if (this.hasEmergencyFund === 'no') {
      cashPct += 20;
      stocksPct -= 15;
      fundsPct -= 5;
    } else if (this.hasEmergencyFund === 'building') {
      cashPct += 10;
      stocksPct -= 10;
    }

    if (this.horizon === 'short') {
      cashPct += 15;
      stocksPct -= 15;
    } else if (this.horizon === 'long') {
      stocksPct += 15;
      cashPct -= 10;
      fundsPct -= 5;
    }

    if (this.riskLevel === 'conservative') {
      fundsPct += 10;
      stocksPct -= 10;
    } else if (this.riskLevel === 'growth') {
      stocksPct += 15;
      cashPct -= 10;
      fundsPct -= 5;
    }

    if (this.savingsBand === 'high' && this.riskLevel !== 'conservative') {
      stocksPct += 5;
      cashPct -= 5;
    }

    // Clamp and normalize to 100%
    cashPct = Math.max(10, Math.min(70, cashPct));
    stocksPct = Math.max(10, Math.min(70, stocksPct));
    fundsPct = Math.max(10, 100 - cashPct - stocksPct);
    const total = cashPct + fundsPct + stocksPct;
    if (total !== 100) {
      fundsPct += 100 - total;
    }

    let title = 'المستثمر المتوازن المنضبط';
    let subtitle = 'توازن بين الأمان النقدي ونمو رأس المال عبر الصناديق والأسهم المنتقاة.';
    if (stocksPct >= 45) {
      title = this.personaShariahStrict ? 'النمو الشرعي الجريء' : 'المستثمر الهجومي طويل الأجل';
      subtitle = 'تركيز أعلى على أسهم القيمة والنمو مع أفق زمني طويل وقدرة على تحمّل التذبذب.';
    } else if (cashPct >= 35) {
      title = 'المتحفظ الباحث عن الأمان';
      subtitle = 'أولوية لبناء صندوق الطوارئ والسيولة وصناديق العائد المستقر قبل زيادة حصة الأسهم.';
    } else if (this.personaShariahStrict) {
      title = 'النمو الشرعي المتدرج';
      subtitle = 'توزيع منضبط يجمع بين السيولة، الصناديق الإسلامية، والأسهم المتوافقة مع الضوابط الشرعية.';
    }

    return {
      title,
      subtitle,
      cashPct,
      fundsPct,
      stocksPct,
      shariahStrict: this.personaShariahStrict,
      updatedAt: new Date().toISOString()
    };
  }

  savePersona(): void {
    try {
      localStorage.setItem(PERSONA_STORAGE_KEY, JSON.stringify(this.computedPersona));
      this.personaSavedNotice = true;
      setTimeout(() => {
        this.personaSavedNotice = false;
      }, 3000);
    } catch {
      // Ignore storage failures.
    }
  }
}
