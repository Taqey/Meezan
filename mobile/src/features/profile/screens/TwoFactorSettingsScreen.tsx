import { useState } from 'react';
import { Header } from '@/components/ui/Header';
import { Load } from '@/components/ui/Load';
import { Screen } from '@/components/ui/Screen';
import { goBack } from '@/lib/nav/goBack';
import { useAccount } from '@/lib/queries/useAccount';
import { TwoFactorOff } from '../components/TwoFactorOff';
import { TwoFactorOn } from '../components/TwoFactorOn';

/** Which way it goes is decided on entry, so saving the recovery codes is not cut short when the account is read again. */
export function TwoFactorSettingsScreen() {
  const account = useAccount();
  const [enabled, setEnabled] = useState(account.data?.twoFactorEnabled);
  if (enabled === undefined && account.data) setEnabled(account.data.twoFactorEnabled);
  if (enabled === undefined) return <Screen header={<Header onBack={goBack} />}><Load query={account}>{() => null}</Load></Screen>;
  return enabled ? <TwoFactorOff /> : <TwoFactorOn />;
}
