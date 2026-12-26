import React from 'react';
import { SiteFooter } from '@/components/ui/SiteFooter';
import { ClosingDownloadSection } from './ClosingDownloadSection';
import { DoorsSection } from './DoorsSection';
import { NumbersRealityAccordion } from './NumbersRealityAccordion';
import { SalaryStoryHero } from './SalaryStoryHero';

export function LandingPageView() {
  return (
    <>
      <main>
        <SalaryStoryHero />
        <NumbersRealityAccordion />
        <DoorsSection />
        <ClosingDownloadSection />
      </main>
      <SiteFooter />
    </>
  );
}
