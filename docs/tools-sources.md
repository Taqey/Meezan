# Sources of the legal figures in the decision tools

Opened and read on 24 December 2026. Every other rate in the tools is typed by the user or labelled as an example.

| Figure | Value | Used in | Source |
| :-- | :-- | :-- | :-- |
| Income tax bands | 0% to 40,000; 10% to 55,000; 15% to 70,000; 20% to 200,000; 22.5% to 400,000; 25% above. The lowest bands disappear above 600,000, 700,000, 800,000 and 900,000. Above 1,200,000: 25% up to it and 27.5% on the rest. Net yearly income is rounded down to 10 pounds | `packages/core/src/tools/salaryTax.ts` | Law 7 of 2024, article 8, Official Gazette 7 bis (a), 21 February 2024, on the tax authority's site: [law_no.7-2024.pdf](https://eta.gov.eg/sites/default/files/2024-03/law_no.7-2024.pdf) |
| Personal exemption | 20,000 a year | same | Same law, article 13 item 1. Repeated in the authority's [questions and answers](https://eta.gov.eg/ar/alasylt-alshayt), which also says insurance is deducted before tax |
| Insured wage, 2027 | 3,200 to 19,300 a month | `packages/core/src/tools/salaryRules.ts` | National Organization for Social Insurance, [22 December 2026](https://www.nosi.gov.eg/ar/News/Pages/2026-12-22.aspx) |
| Insured wage, 2026 | 2,700 to 16,700 a month | same | Same body, [30 November 2025](https://www.nosi.gov.eg/ar/News/Pages/2025-11-30.aspx) |
| Employee's pension share | 9.5% from 1 January 2027 | same | Same notice of 22 December 2026. Before it 9%: Law 148 of 2019, article 19 |
| Employee's end-of-service and health shares | 1% and 1% | same | Law 148 of 2019, articles 36 and 70. Read in an [English translation](https://eg.andersen.com/wp-content/uploads/2025/06/Law-No.-148-of-the-Year-2019-1.pdf) (pages 33 and 46) and an [Arabic copy](https://ar.wikisource.org/wiki/قانون_148_لسنة_2019_قانون_التأمينات_الإجتماعية_والمعاشات); neither is hosted by the state |
| Tax on treasury bill returns | 20%, nothing deducted, taken at source | `packages/core/src/tools/treasuryBill.ts` | Law 91 of 2005, article 58, second paragraph, as replaced by Law 30 of 2023, Official Gazette 24 (supplement), 15 June 2023, page 15: [law_no.30-2023.pdf](https://www.eta.gov.eg/sites/default/files/2024-03/law_no.30-2023.pdf) |

## What the salary tool leaves out

- It treats the whole gross salary as the insured wage. Some employers insure a lower one, which raises the net.
- Employees under the comprehensive health insurance law pay other health shares.
- Any other deduction by the employer, and the exemptions for private insurance and pension funds.

## Check again

- Every December: the insured wage limits for the new year.
- Whenever the income tax law changes. No later change of the bands was found: a tax summary [reviewed on 17 August 2026](https://taxsummaries.pwc.com/egypt/individual/taxes-on-personal-income) still lists the same ones.
