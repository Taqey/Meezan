-- The constants of the decision tools. Safe to run again: it only adds what is missing and never changes a value the admin set.
-- How to run it, and what to do after: docs/deploy.md, "Constants of the tools".
INSERT INTO assistant.Assumptions ([Key], Value, AsOf, Source, UpdatedAt)
SELECT r.[Key], r.Value, r.AsOf, r.Source, SYSUTCDATETIME()
FROM (VALUES
    (N'certificate.3y', 18.75, '2026-12-24', N'National Bank of Egypt, Platinum fixed 3 years, paid monthly. banker.news/170403'),
    (N'bill.91', 25.161, '2026-12-20', N'Auction average, before tax. egypttelegraph.com/news/307428'),
    (N'bill.182', 25.806, '2026-12-24', N'Auction average, before tax. youlyou.com/128338'),
    (N'bill.273', 26.331, '2026-12-20', N'Auction average, before tax. egypttelegraph.com/news/307428'),
    (N'bill.364', 26.517, '2026-12-24', N'Auction average, before tax. youlyou.com/128338'),
    (N'fx.usd', 53.85, '2026-12-24', N'Central Bank of Egypt, buying. cnnbusinessarabic.com/finance-markets/1154967'),
    (N'fx.eur', 57.47, '2026-12-24', N'Central Bank of Egypt, buying. bnok24.com, 24 December 2026'),
    (N'fx.sar', 14.35, '2026-12-24', N'Central Bank of Egypt, buying. bnok24.com, 24 December 2026'),
    (N'fx.aed', 14.66, '2026-12-24', N'Central Bank of Egypt, buying. bnok24.com, 24 December 2026'),
    (N'fx.kwd', 173.71, '2026-12-24', N'Central Bank of Egypt, buying. bnok24.com, 24 December 2026'),
    (N'school.feeGrowth', 10, '2026-12-20', N'Ministry of Education cap for private and international schools. enterpriseam.com, 21 December 2026')
) AS r ([Key], Value, AsOf, Source)
WHERE NOT EXISTS (SELECT 1 FROM assistant.Assumptions AS a WITH (UPDLOCK, HOLDLOCK) WHERE a.[Key] = r.[Key]);
