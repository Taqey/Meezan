import { Group } from '@/components/ui/Group';
import { Header } from '@/components/ui/Header';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Toggle } from '@/components/ui/Toggle';
import { usePreferences } from '@/lib/preferences/preferencesStore';
import { useSettingsSync } from '@/lib/preferences/useSettingsSync';
import { toast } from '@/lib/toast/toast';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { askPermission } from '../hooks/schedule';

export function NotificationSettingsScreen() {
  const { t } = useLocale();
  const { notifyDueDates, notifyOverspend, notifyPayday } = usePreferences();
  const change = useSettingsSync();
  const set = (key: 'notifyDueDates' | 'notifyOverspend' | 'notifyPayday') => (on: boolean) => {
    change({ [key]: on });
    if (on) void askPermission().then((ok) => { if (!ok) toast(t('notifications.denied')); });
  };
  return (
    <Screen header={<Header onBack={goBack} />}>
      <Title title={t('notifications.title')} note={t('notifications.note')} />
      <Group style={{ marginTop: 18 }}>
        <Toggle title={t('notifications.due')} note={t('notifications.dueNote')} on={notifyDueDates} onChange={set('notifyDueDates')} />
        <Toggle title={t('notifications.extras')} note={t('notifications.extrasNote')} on={notifyOverspend} onChange={set('notifyOverspend')} />
        <Toggle title={t('notifications.payday')} note={t('notifications.paydayNote')} on={notifyPayday} onChange={set('notifyPayday')} />
      </Group>
    </Screen>
  );
}
