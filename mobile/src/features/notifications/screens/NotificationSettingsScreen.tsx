import { Group } from '@/components/ui/Group';
import { Header } from '@/components/ui/Header';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Toggle } from '@/components/ui/Toggle';
import { useDividendChoice } from '@/lib/dividends/dividendChoice';
import { usePreferences } from '@/lib/preferences/preferencesStore';
import { useSettingsSync } from '@/lib/preferences/useSettingsSync';
import { toast } from '@/lib/toast/toast';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { askPermission } from '../hooks/schedule';

export function NotificationSettingsScreen() {
  const { t } = useLocale();
  const { notifyDueDates, notifyOverspend } = usePreferences();
  const dividends = useDividendChoice();
  const change = useSettingsSync();
  const ask = () => void askPermission().then((ok) => { if (!ok) toast(t('notifications.denied')); });
  const set = (key: 'notifyDueDates' | 'notifyOverspend') => (on: boolean) => {
    change({ [key]: on });
    if (on) ask();
  };
  return (
    <Screen header={<Header onBack={goBack} />}>
      <Title title={t('notifications.title')} note={t('notifications.note')} />
      <Group style={{ marginTop: 18 }}>
        <Toggle title={t('notifications.due')} note={t('notifications.dueNote')} on={notifyDueDates} onChange={set('notifyDueDates')} />
        <Toggle title={t('notifications.extras')} note={t('notifications.extrasNote')} on={notifyOverspend} onChange={set('notifyOverspend')} />
        <Toggle testID="notify-dividends" title={t('notifications.dividends')} note={t('notifications.dividendsNote')} on={dividends.on} onChange={(on) => { dividends.set(on); if (on) ask(); }} />
      </Group>
    </Screen>
  );
}
