import { Component, ElementRef, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ApiService } from '../../../core/api/api.service';
import { MotionService } from '../../../core/services/motion.service';
import {
  LucideAngularModule,
  Compass,
  Calculator,
  Building2,
  Flame,
  ArrowLeft,
  ArrowRight,
  RotateCcw,
  ShieldCheck,
  Sparkles,
  TrendingUp,
  CheckCircle2,
  ExternalLink
} from 'lucide-angular';
import {
  DEFAULT_ASSISTANT_CONFIG,
  type ExperienceMode,
  type FinancialHealthResult,
  type HealthRawInput,
  type InvestmentRawInput,
  type InvestmentResult,
  computeFinancialHealth,
  computeInvestment,
  computeNewInstallment
} from '../engine/assistant-calc';
import {
  FundRecommenderService,
  type FundBucketKey,
  type RecommendedFundMatch
} from '../services/fund-recommender.service';

export type AssistantMode = 'journey' | 'financing' | 'realestate' | 'inflation';
export type WizardStepId = 'h1' | 'h2' | 'h3' | 'h4' | 'h5' | 'i1' | 'i2' | 'i3' | 'i4' | 'p' | 'dash';

export interface SavedAssistantProfile {
  investorType: string;
  investorTypeAr: string;
  methodName: string;
  experienceMode: ExperienceMode;
  halalOnly: boolean;
  monthlyInvestAmount: number;
  percentages: { fi: number; core: number; gold: number; sat: number };
  updatedAt: string;
}

const PROFILE_STORAGE_KEY = 'meezan_assistant_profile';

@Component({
  selector: 'app-assistant-page',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, LucideAngularModule],
  templateUrl: './assistant-page.component.html',
  styleUrl: './assistant-page.component.css',
})
export class AssistantPageComponent implements OnInit {
  readonly CompassIcon = Compass;
  readonly CalculatorIcon = Calculator;
  readonly BuildingIcon = Building2;
  readonly FlameIcon = Flame;
  readonly ArrowLeftIcon = ArrowLeft;
  readonly ArrowRightIcon = ArrowRight;
  readonly ResetIcon = RotateCcw;
  readonly ShieldCheckIcon = ShieldCheck;
  readonly SparklesIcon = Sparkles;
  readonly TrendingUpIcon = TrendingUp;
  readonly CheckIcon = CheckCircle2;
  readonly ExternalIcon = ExternalLink;

  mode: AssistantMode = 'journey';
  step: WizardStepId = 'h1';
  stepError = '';
  savedNotice = false;

  h: HealthRawInput = {
    age: 28,
    incomeType: 'fixed',
    income: 22000,
    minIncome: 15000,
    essentials: 11000,
    installments: 2000,
    wants: 4500,
    hasDebt: 'no',
    debtBalance: 0,
    debtRate: 0,
    cash: 45000,
    emMode: 'unknown',
    emAmount: 0,
    stability: 'medium',
    earners: '1',
    dependents: 'no',
    ausChoice: '',
    ausValue: 0
  };

  inv: InvestmentRawInput = {
    q1: '5',
    q2: '5',
    q3: '5',
    q4: '5',
    q5: '5',
    q6: '0',
    q7: '5',
    q8: 'maybe',
    q9: '3_to_5',
    q10: 'somewhat',
    q11: 'yes',
    experienceMode: 'hands_off',
    manualRemoveGold: false
  };

  newInst: number | string = '';

  readonly presets: Array<{ label: string; h: HealthRawInput; inv: InvestmentRawInput }> = [
    {
      label: 'أحمد (28 سنة · موظف)',
      h: { age: 28, incomeType: 'fixed', income: 20000, essentials: 12000, installments: 2000, wants: 6000, hasDebt: 'no', cash: 40000, emMode: 'unknown', stability: 'medium', earners: '1', dependents: 'no', ausChoice: 'yes' },
      inv: { q1: '5', q2: '5', q3: '5', q4: '5', q5: '5', q6: '0', q7: '5', q8: 'maybe', q9: '3_to_5', q10: 'somewhat', q11: 'yes', experienceMode: 'hands_off', manualRemoveGold: false }
    },
    {
      label: 'سارة (30 سنة · دخلين)',
      h: { age: 30, incomeType: 'fixed', income: 32000, essentials: 14000, installments: 0, wants: 8000, hasDebt: 'no', cash: 250000, emMode: 'amount', emAmount: 100000, stability: 'stable', earners: '2', dependents: 'no' },
      inv: { q1: '10', q2: '10', q3: '10', q4: '10', q5: '10', q6: '10', q7: '10', q8: 'no', q9: '6_to_10', q10: 'not', q11: 'no', experienceMode: 'self_directed', manualRemoveGold: false }
    },
    {
      label: 'كريم (عليه دين بفايدة)',
      h: { age: 32, incomeType: 'fixed', income: 25000, essentials: 11000, installments: 3000, wants: 6000, hasDebt: 'yes', debtBalance: 60000, debtRate: 36, cash: 20000, emMode: 'amount', emAmount: 15000, stability: 'medium', earners: '1', dependents: 'no' },
      inv: { q1: '5', q2: '5', q3: '5', q4: '5', q5: '5', q6: '5', q7: '5', q8: 'maybe', q9: '3_to_5', q10: 'not', q11: 'no', experienceMode: 'hands_off', manualRemoveGold: false }
    },
    {
      label: 'محمود (دخل متغير)',
      h: { age: 35, incomeType: 'variable', income: 25000, minIncome: 12000, essentials: 11000, installments: 0, wants: 7000, hasDebt: 'no', cash: 30000, emMode: 'amount', emAmount: 20000, stability: 'medium', earners: '1', dependents: 'no' },
      inv: { q1: '5', q2: '5', q3: '5', q4: '5', q5: '5', q6: '5', q7: '5', q8: 'maybe', q9: '3_to_5', q10: 'somewhat', q11: 'yes', experienceMode: 'hands_off', manualRemoveGold: false }
    }
  ];

  healthResult: FinancialHealthResult = computeFinancialHealth(this.h);
  invResult: InvestmentResult = computeInvestment(this.healthResult, this.inv);
  fundMatches: RecommendedFundMatch[] = [];
  loadingFunds = false;

  // Companion Tools State
  // 1. Financing
  assetPrice = 100000;
  downPaymentPct = 20;
  months = 24;
  annualRatePct = 22;
  altReturnPct = 20;
  shariahOnly = true;

  // 2. Real Estate
  propertyPrice = 3000000;
  monthlyRent = 15000;
  rentGrowthPct = 10;
  propDownPct = 20;
  propYears = 7;
  propRatePct = 18;
  propAppreciationPct = 15;
  investReturnPct = 20;

  // 3. Inflation
  infAmount = 100000;
  infYears = 5;
  infRatePct = 14.5;
  infAltReturnPct = 21;

  readonly typeArMap: Record<string, string> = {
    Conservative: 'تحفظي',
    Balanced: 'متوازن',
    Aggressive: 'هجومي'
  };

  liveConfig = JSON.parse(JSON.stringify(DEFAULT_ASSISTANT_CONFIG));

  constructor(
    private readonly route: ActivatedRoute,
    private readonly recommender: FundRecommenderService,
    private readonly api: ApiService,
    private readonly motion: MotionService,
    private readonly host: ElementRef<HTMLElement>
  ) {}

  ngOnInit(): void {
    this.api.getPublicSettings().subscribe({
      next: (s) => {
        const numOr = (k: string, fb: number) => {
          const v = Number(s?.[k]);
          return Number.isFinite(v) && v > 0 ? v : fb;
        };
        this.liveConfig.inflationRate = numOr('ASSISTANT_INFLATION_RATE', this.liveConfig.inflationRate);
        this.liveConfig.debtRefRate = numOr('ASSISTANT_DEBT_REF_RATE', this.liveConfig.debtRefRate);
        this.liveConfig.debtMargin = numOr('ASSISTANT_DEBT_MARGIN', this.liveConfig.debtMargin);
        this.liveConfig.dtiThresholds.green = numOr('ASSISTANT_DTI_GREEN', this.liveConfig.dtiThresholds.green);
        this.liveConfig.dtiThresholds.yellow = numOr('ASSISTANT_DTI_YELLOW', this.liveConfig.dtiThresholds.yellow);
        this.liveConfig.dtiThresholds.orange = numOr('ASSISTANT_DTI_ORANGE', this.liveConfig.dtiThresholds.orange);
        this.liveConfig.illustrativeReturns.fi = numOr('ASSISTANT_RET_FI', this.liveConfig.illustrativeReturns.fi);
        this.liveConfig.illustrativeReturns.index = numOr('ASSISTANT_RET_INDEX', this.liveConfig.illustrativeReturns.index);
        this.liveConfig.illustrativeReturns.gold = numOr('ASSISTANT_RET_GOLD', this.liveConfig.illustrativeReturns.gold);
        this.infRatePct = this.liveConfig.inflationRate;
        this.recomputeAll();
      },
      error: () => {}
    });

    this.route.queryParamMap.subscribe((params) => {
      const m = params.get('mode') || params.get('tab');
      if (m === 'financing' || m === 'realestate' || m === 'inflation' || m === 'journey') {
        this.mode = m;
      }
      if (params.get('preset') === 'dash') {
        this.jumpToDashboard();
      }
    });
    this.recomputeAll();
  }

  setMode(m: AssistantMode): void {
    this.mode = m;
  }

  applyPreset(idx: number): void {
    const p = this.presets[idx];
    if (!p) return;
    this.h = { ...p.h };
    this.inv = { ...p.inv };
    this.stepError = '';
    this.jumpToDashboard();
  }

  resetWizard(): void {
    this.step = 'h1';
    this.stepError = '';
  }

  get activeSteps(): WizardStepId[] {
    const hh = computeFinancialHealth(this.h, this.liveConfig);
    const list: WizardStepId[] = ['h1', 'h2'];
    if (Number(this.h.installments) > 0) list.push('h3');
    list.push('h4');
    if (hh.showAusterity) list.push('h5');
    if (hh.S_prime > 0) list.push('i1', 'i2', 'i3', 'i4');
    list.push('p', 'dash');
    return list;
  }

  get stepProgressPct(): number {
    const steps = this.activeSteps;
    const idx = Math.max(0, steps.indexOf(this.step));
    return Math.round((idx / Math.max(1, steps.length - 1)) * 100);
  }

  nextStep(): void {
    this.stepError = '';
    if (this.step === 'h1' && (!this.h.income || Number(this.h.income) <= 0)) {
      this.stepError = 'من فضلك اكتب دخلك الشهري برقم أكبر من صفر.';
      return;
    }
    if (this.step === 'h5' && !this.h.ausChoice) {
      this.stepError = 'اختار إجابة بخصوص خطة التقشف قبل المتابعة.';
      return;
    }
    const steps = this.activeSteps;
    const idx = steps.indexOf(this.step);
    const next = steps[Math.min(steps.length - 1, idx + 1)];
    this.step = next;
    if (next === 'dash') {
      this.recomputeAll();
    } else {
      setTimeout(() => this.motion.animateStepTransition(this.host.nativeElement.querySelector('.wizard-card')), 0);
    }
  }

  prevStep(): void {
    this.stepError = '';
    const steps = this.activeSteps;
    const idx = steps.indexOf(this.step);
    this.step = steps[Math.max(0, idx - 1)];
    setTimeout(() => this.motion.animateStepTransition(this.host.nativeElement.querySelector('.wizard-card')), 0);
  }

  jumpToDashboard(): void {
    this.step = 'dash';
    this.recomputeAll();
  }

  recomputeAll(): void {
    this.healthResult = computeFinancialHealth(this.h, this.liveConfig);
    this.invResult = computeInvestment(this.healthResult, this.inv, this.liveConfig);
    this.persistProfile();
    setTimeout(() => this.motion.animateNumberLineBars(this.host.nativeElement), 0);

    if (!this.invResult.skipped && this.inv.experienceMode === 'hands_off') {
      this.fetchFundRecommendations();
    } else {
      this.fundMatches = [];
    }
  }

  toggleGoldOverride(): void {
    this.inv.manualRemoveGold = !this.inv.manualRemoveGold;
    this.recomputeAll();
  }

  setExperienceMode(mode: ExperienceMode): void {
    this.inv.experienceMode = mode;
    if (this.step === 'dash') {
      this.recomputeAll();
    }
  }

  private fetchFundRecommendations(): void {
    const inv = this.invResult;
    if (inv.skipped || !inv.amounts || !inv.percentages) return;

    const buckets: Array<{ key: FundBucketKey; categoryLabel: string; amount: number; pct: number }> = [];
    if (inv.amounts.fi > 0) {
      buckets.push({ key: 'fi', categoryLabel: 'دخل ثابت ونقدي', amount: inv.amounts.fi, pct: inv.percentages.fi });
    }
    if (inv.amounts.core > 0) {
      buckets.push({ key: 'core', categoryLabel: 'صناديق المؤشرات والأسهم العامة', amount: inv.amounts.core, pct: inv.percentages.core });
    }
    if (inv.amounts.secDef > 0) {
      buckets.push({ key: 'secDef', categoryLabel: 'صناديق دفاعية ومتوازنة', amount: inv.amounts.secDef, pct: Math.round((inv.amounts.secDef / (inv.amountsBase || 1)) * 1000) / 10 });
    }
    if (inv.amounts.secTech > 0) {
      buckets.push({ key: 'secGrowth', categoryLabel: `صناديق النمو (${inv.growthName || 'قطاعات'})`, amount: inv.amounts.secTech, pct: Math.round((inv.amounts.secTech / (inv.amountsBase || 1)) * 1000) / 10 });
    }
    if (inv.amounts.gold > 0) {
      buckets.push({ key: 'gold', categoryLabel: 'صناديق الذهب والمعادن', amount: inv.amounts.gold, pct: inv.percentages.gold });
    }

    if (!buckets.length) {
      this.fundMatches = [];
      return;
    }

    this.loadingFunds = true;
    const halalOnly = this.inv.q11 === 'yes' || this.inv.q11 === true;
    this.recommender.getBestFundsForBuckets(buckets, halalOnly).subscribe((matches) => {
      this.fundMatches = matches;
      this.loadingFunds = false;
    });
  }

  private persistProfile(): void {
    if (this.invResult.skipped || !this.invResult.percentages) return;
    const profile: SavedAssistantProfile = {
      investorType: this.invResult.investorType || 'Balanced',
      investorTypeAr: this.typeArMap[this.invResult.investorType || 'Balanced'] || 'متوازن',
      methodName: this.invResult.selectedMethod?.name || '',
      experienceMode: (this.inv.experienceMode as ExperienceMode) || 'hands_off',
      halalOnly: this.inv.q11 === 'yes' || this.inv.q11 === true,
      monthlyInvestAmount: this.invResult.amountsBase || 0,
      percentages: this.invResult.percentages,
      updatedAt: new Date().toISOString()
    };
    try {
      localStorage.setItem(PROFILE_STORAGE_KEY, JSON.stringify(profile));
    } catch {
      // Ignore storage failures.
    }
  }

  saveProfileExplicit(): void {
    this.persistProfile();
    this.savedNotice = true;
    setTimeout(() => (this.savedNotice = false), 3000);
  }

  get newInstallmentImpact() {
    return computeNewInstallment(this.healthResult, this.newInst);
  }

  // ---- Companion 1: Financing ----
  get downPaymentAmount(): number {
    return Math.max(0, this.assetPrice) * (Math.min(100, Math.max(0, this.downPaymentPct)) / 100);
  }
  get financedPrincipal(): number {
    return Math.max(0, this.assetPrice - this.downPaymentAmount);
  }
  get totalFinancingCost(): number {
    return this.financedPrincipal * (Math.max(0, this.annualRatePct) / 100) * (Math.max(1, this.months) / 12);
  }
  get monthlyInstallment(): number {
    return (this.financedPrincipal + this.totalFinancingCost) / Math.max(1, this.months);
  }
  get opportunityGainOnCash(): number {
    return this.financedPrincipal * 0.55 * (Math.max(0, this.altReturnPct) / 100) * (Math.max(1, this.months) / 12);
  }
  get netInstallmentAdvantage(): number {
    return this.opportunityGainOnCash - this.totalFinancingCost;
  }

  // ---- Companion 2: Real Estate ----
  get propDownAmount(): number {
    return Math.max(0, this.propertyPrice) * (Math.min(100, Math.max(0, this.propDownPct)) / 100);
  }
  get propMonthlyInstallment(): number {
    const p = Math.max(0, this.propertyPrice - this.propDownAmount);
    const y = Math.max(1, this.propYears);
    return (p + p * (Math.max(0, this.propRatePct) / 100) * y) / (y * 12);
  }
  get totalCumulativeRent(): number {
    let total = 0;
    let annual = Math.max(0, this.monthlyRent) * 12;
    for (let y = 0; y < Math.max(1, this.propYears); y++) {
      total += annual;
      annual *= 1 + Math.max(0, this.rentGrowthPct) / 100;
    }
    return total;
  }
  get futurePropertyValue(): number {
    return Math.max(0, this.propertyPrice) * Math.pow(1 + Math.max(0, this.propAppreciationPct) / 100, Math.max(1, this.propYears));
  }
  get rentInvestedPortfolioValue(): number {
    const r = Math.max(0, this.investReturnPct) / 100;
    let portfolio = this.propDownAmount;
    let annualRent = Math.max(0, this.monthlyRent) * 12;
    const annualInst = this.propMonthlyInstallment * 12;
    for (let y = 0; y < Math.max(1, this.propYears); y++) {
      portfolio = (portfolio + Math.max(0, annualInst - annualRent)) * (1 + r);
      annualRent *= 1 + Math.max(0, this.rentGrowthPct) / 100;
    }
    return portfolio;
  }

  // ---- Companion 3: Inflation ----
  get cashRealValueAfterInflation(): number {
    return Math.max(0, this.infAmount) / Math.pow(1 + Math.max(0, this.infRatePct) / 100, Math.max(1, this.infYears));
  }
  get investedRealValueAfterInflation(): number {
    const nominal = Math.max(0, this.infAmount) * Math.pow(1 + Math.max(0, this.infAltReturnPct) / 100, Math.max(1, this.infYears));
    return nominal / Math.pow(1 + Math.max(0, this.infRatePct) / 100, Math.max(1, this.infYears));
  }
}
