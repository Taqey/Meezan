import type { LoginBody } from '@meezan/core/contracts/account/LoginBody';
import type { LoginResultDto } from '@meezan/core/contracts/account/LoginResultDto';
import type { NoticeDto } from '@meezan/core/contracts/account/NoticeDto';
import type { RegisterBody } from '@meezan/core/contracts/account/RegisterBody';
import type { SessionDto } from '@meezan/core/contracts/account/SessionDto';
import type { TwoFactorLoginBody } from '@meezan/core/contracts/account/TwoFactorLoginBody';
import type { UpdateAccountBody } from '@meezan/core/contracts/account/UpdateAccountBody';
import type { VerifyCodeBody } from '@meezan/core/contracts/account/VerifyCodeBody';
import { cairoToday } from '@/lib/dates/cairoToday';
import { commitmentName } from '../commitmentName';
import type { MockRequest, MockRoutes } from '../MockContext';
import { MockError } from '../MockError';
import type { MockState } from '../MockState';
import { categories } from '../categories';
import { legalText } from '../data/legalText';
import { pendingSteps, picture, soonDue } from '../money';
import { emptyState, scenario } from '../scenarios';
import { daysBetween } from '@meezan/core/money/dates/daysBetween';

/** Shaped like a real token, so the app can read whose it is. */
const session = ({ state }: MockRequest): SessionDto => ({ accessToken: `mock.${btoa(JSON.stringify({ sub: `user-${state.email}` }))}.${Date.now()}`, refreshToken: `mock-refresh-${Date.now()}`, expiresAt: new Date(Date.now() + 15 * 60_000).toISOString(), ...(state.needsDetails ? { needsDetails: true } : {}) });
const LEGAL_VERSION = 1;
const RECOVERY = ['4F7K-92QD', '8MXR-31LP', 'C6TW-75HN', '9ZBA-48VE', '2JGY-60SK', 'X5PD-17MC', 'R3NU-84FQ', '7HLE-29TB'];

const checkCode = (code: string, r: MockRequest) => {
  if (!/^\d{6}$/.test(code) || code === '000000') throw new MockError(400, { ar: 'الكود ده مش صح. راجعه وجرّب تاني.', en: 'That code isn’t right. Check it and try again.' }, r.lang, 'wrongCode');
};
const checkPassword = (password: string, r: MockRequest) => {
  if (r.state.password !== password && (r.state.password !== 'mock-pass-1' || password === 'wrong')) throw new MockError(400, { ar: 'الباسورد غلط.', en: 'Wrong password.' }, r.lang, 'wrongPassword');
};

export function noticesOf(s: MockState, lang: 'ar' | 'en'): NoticeDto[] {
  if (pendingSteps(s).length) return [];
  const p = picture(s);
  const out: NoticeDto[] = soonDue(s, p).map((x) => ({ code: 'dueSoon', name: commitmentName(x, lang), amount: x.amount, days: daysBetween(p.today, x.nextDue), on: x.nextDue, link: 'commitments' }));
  const left = p.limits.extrasLimit - p.extrasSpent;
  if (p.limits.extrasLimit > 0 && left / p.limits.extrasLimit < 0.3) out.push({ code: 'extrasNearLimit', amount: left, link: 'home' });
  const salary = s.details.incomeKinds.includes('salary');
  if (p.period.paydayWindow && salary) out.push({ code: 'paydayDue', link: 'home' });
  else if (p.period.daysLeft <= 7) out.push({ code: salary ? 'paydayNear' : 'monthEnding', days: p.period.daysLeft, link: 'month' });
  return out;
}

export const accountRoutes: MockRoutes = {
  'POST /auth/register': (r) => {
    const { email, password, lang, acceptedTermsVersion: _, acceptedPrivacyVersion: __, ...details } = r.body as RegisterBody;
    if (email.startsWith('taken@')) throw new MockError(409, { ar: 'الإيميل ده مسجّل قبل كده. ادخل بيه.', en: 'This email already has an account. Log in with it.' }, r.lang, 'emailTaken');
    const next = emptyState();
    r.replace({ ...next, email, password, verified: false, details, settings: { ...next.settings, lang }, setupDay: cairoToday() });
  },
  'POST /auth/verify-email': (r) => { checkCode((r.body as VerifyCodeBody).code, r); r.state.verified = true; return session(r); },
  'POST /auth/resend-code': () => undefined,
  'POST /auth/login': (r): LoginResultDto => {
    const { email, password } = r.body as LoginBody;
    const known = r.state.email === email && r.state.password !== 'mock-pass-1';
    if (known ? r.state.password !== password : password === 'wrong') throw new MockError(401, { ar: 'الإيميل أو الباسورد غلط.', en: 'Wrong email or password.' }, r.lang, 'badLogin');
    if (known && !r.state.verified) return { emailUnverified: true };
    // Any other email opens the sample account, so there is always something to look at.
    if (!known && !r.state.twoFactor) r.replace({ ...scenario('year'), email });
    return r.state.twoFactor ? { challengeToken: 'mock-challenge' } : { session: session({ ...r, state: { ...r.state, email } }) };
  },
  'POST /auth/2fa/login': (r) => { const { code } = r.body as TwoFactorLoginBody; if (!RECOVERY.includes(code)) checkCode(code, r); return session(r); },
  'POST /auth/refresh': (r) => session(r),
  'POST /auth/logout': () => undefined,
  'POST /auth/forgot': () => undefined,
  'POST /auth/reset/verify': (r) => { checkCode((r.body as VerifyCodeBody).code, r); return { resetToken: 'mock-reset' }; },
  'POST /auth/reset': (r) => { r.state.password = (r.body as { password: string }).password; return r.state.twoFactor ? undefined : session(r); },
  'POST /auth/password': (r) => { const { current, next } = r.body as { current: string; next: string }; checkPassword(current, r); r.state.password = next; },
  'POST /auth/2fa/setup': (r) => ({ key: 'JB4XQK2M7TPLW9RDJB4XQK2M7TPLW9RD', uri: `otpauth://totp/Meezan:${encodeURIComponent(r.state.email)}?secret=JB4XQK2M7TPLW9RD&issuer=Meezan` }),
  'POST /auth/2fa/enable': (r) => { checkCode((r.body as { code: string }).code, r); r.state.twoFactor = true; return { recoveryCodes: RECOVERY }; },
  'POST /auth/2fa/disable': (r) => { const { password, code } = r.body as { password: string; code: string }; checkPassword(password, r); checkCode(code, r); r.state.twoFactor = false; },
  'GET /me': ({ state: s }) => ({ email: s.email, twoFactorEnabled: s.twoFactor, ...(s.needsDetails ? { needsDetails: true } : { details: s.details }) }),
  'PUT /me': (r) => {
    const { acceptedTermsVersion, acceptedPrivacyVersion, ...details } = r.body as UpdateAccountBody;
    if (r.state.needsDetails && (acceptedTermsVersion !== LEGAL_VERSION || acceptedPrivacyVersion !== LEGAL_VERSION)) throw new MockError(400, { ar: 'لازم توافق على الشروط الحالية.', en: 'Accept the current terms first.' }, r.lang, 'termsRequired');
    r.state.details = details;
    delete r.state.needsDetails;
  },
  'DELETE /me': (r) => { checkPassword((r.body as { password: string }).password, r); r.replace(emptyState()); },
  'GET /me/export': (r) => {
    const parts = (r.query.get('parts') ?? '').split(',');
    const names = new Map(categories(r.lang).map((x) => [x.id, x.name]));
    const s = r.state;
    const rows: (string | number)[][] = [];
    if (parts.includes('profile')) rows.push(['email', s.email], ['name', `${s.details.firstName} ${s.details.lastName}`], []);
    if (parts.includes('expenses')) rows.push(['date', 'expense', 'amount'], ...s.expenses.map((x) => [x.on, x.note ?? names.get(x.categoryId) ?? '', x.amount]), []);
    if (parts.includes('commitments')) rows.push(['commitment', 'amount', 'next'], ...s.commitments.map((x) => [commitmentName(x, r.lang), x.amount, x.nextDue]), []);
    if (parts.includes('savings')) rows.push(['savings', 'amount', 'place'], ...s.savings.map((x) => [x.kind, x.amount, x.place ?? '']));
    return `\ufeff${rows.map((row) => row.map((cell) => `"${String(cell).replace(/"/g, '""')}"`).join(',')).join('\r\n')}`;
  },
  'GET /settings': (r) => r.state.settings,
  'PUT /settings': (r) => { r.state.settings = r.body as MockState['settings']; return r.state.settings; },
  'GET /notices': (r) => noticesOf(r.state, r.lang),
  'POST /support': () => undefined,
  'POST /devices': () => undefined,
  'GET /legal/:kind': (r) => ({ kind: r.params[0], version: LEGAL_VERSION, sections: legalText[r.params[0] === 'privacy' ? 'privacy' : 'terms'][r.lang] }),
};
