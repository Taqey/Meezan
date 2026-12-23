import type { CommitmentType } from '@meezan/core/contracts/money/CommitmentType';

type Family = 'loan' | 'gameya' | 'card' | 'dated';

/** How each type is paid: its family decides the questions, `every` the usual period in months. */
export const commitmentKinds: Record<CommitmentType, { family: Family; every: number }> = {
  school: { family: 'loan', every: 6 }, gameya: { family: 'gameya', every: 1 }, mobile: { family: 'loan', every: 1 }, appliances: { family: 'loan', every: 1 }, fittings: { family: 'loan', every: 1 }, car: { family: 'loan', every: 1 },
  flat: { family: 'loan', every: 3 }, loan: { family: 'loan', every: 1 }, creditCard: { family: 'card', every: 1 }, borrowed: { family: 'loan', every: 1 },
  carLicence: { family: 'dated', every: 12 }, insurance: { family: 'dated', every: 12 }, eid: { family: 'dated', every: 12 }, ramadan: { family: 'dated', every: 12 }, summer: { family: 'dated', every: 12 }, other: { family: 'dated', every: 12 },
};

export const commitmentGroups: readonly { key: 'debts' | 'dated'; types: readonly CommitmentType[] }[] = [
  { key: 'debts', types: ['school', 'gameya', 'mobile', 'appliances', 'fittings', 'car', 'flat', 'loan', 'creditCard', 'borrowed'] },
  { key: 'dated', types: ['carLicence', 'insurance', 'eid', 'ramadan', 'summer', 'other'] },
];
