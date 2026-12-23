import { assistantPath } from '../src/assistant/assistantPath';
import cases from '../src/assistant/cases.json';
import { healthScore } from '../src/assistant/healthScore';
import { investmentPlan } from '../src/assistant/investmentPlan';
import { runCases } from './support/runCases';

runCases(cases, { investmentPlan, assistantPath, healthScore });
