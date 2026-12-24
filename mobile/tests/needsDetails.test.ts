import { api } from '@/lib/apiClient';
import { cairoToday } from '@/lib/dates/cairoToday';
import { mockServer } from '@/lib/mock/mockTransport';
import { useOutbox } from '@/lib/offline/outboxStore';
import { useSession } from '@/lib/session/sessionStore';

const details = { firstName: 'منى', lastName: 'أحمد', birthYear: 1997, gender: 'female', incomeKinds: ['salary'], dependants: 0, hasSecondIncome: null };

beforeEach(() => {
  mockServer.delay = 0;
  mockServer.use('moved');
  useSession.getState().save({ accessToken: `h.${btoa('{"sub":"mona"}')}.s`, refreshToken: 'r', expiresAt: '2099-01-01T00:00:00Z' });
  useOutbox.getState().clear();
});

describe('an account moved from the old site', () => {
  it('is asked for its details, and stays signed in', async () => {
    await expect(api.get('/home')).rejects.toMatchObject({ status: 409, code: 'detailsRequired' });
    expect(useSession.getState()).toMatchObject({ status: 'in', session: { needsDetails: true } });
  });

  it('opens after the current terms are accepted, not before', async () => {
    await expect(api.put('/me', { ...details, acceptedTermsVersion: 0, acceptedPrivacyVersion: 1 })).rejects.toMatchObject({ status: 400, code: 'termsRequired' });
    await api.put('/me', { ...details, acceptedTermsVersion: 1, acceptedPrivacyVersion: 1 });
    await expect(api.get('/home')).resolves.toBeTruthy();
  });

  it('never takes this conflict for an expense that already arrived', async () => {
    await expect(useOutbox.getState().add({ clientId: 'x', amount: 85, categoryId: 105, on: cairoToday() })).resolves.toMatchObject({ saved: false });
    expect(useOutbox.getState().waiting).toHaveLength(1);
  });
});
