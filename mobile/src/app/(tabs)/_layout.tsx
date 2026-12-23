import { Redirect } from 'expo-router';
import { Tabs } from 'expo-router/js-tabs';
import { Dock } from '@/components/ui/Dock';
import type { DockItem } from '@/components/ui/Dock';
import { ReminderSync } from '@/features/notifications/components/ReminderSync';
import { useOutboxSync } from '@/lib/offline/useOutboxSync';
import { useSession } from '@/lib/session/sessionStore';
import { useLocale } from '@/providers/useLocale';

export default function TabsLayout() {
  const { t } = useLocale();
  const status = useSession((s) => s.status);
  useOutboxSync();
  const items: readonly DockItem[] = [
    { key: 'home', title: t('dock.home'), icon: 'home' }, { key: 'assistant', title: t('dock.assistant'), icon: 'compass' }, { key: 'expenses', title: t('dock.expenses'), icon: 'wallet-tab' },
    { key: 'decisions', title: t('dock.decisions'), icon: 'fork' }, { key: 'markets', title: t('dock.markets'), icon: 'chart' },
  ];
  if (status === 'out') return <Redirect href="/intro" />;
  return (
    <>
    <ReminderSync />
    <Tabs screenOptions={{ headerShown: false, sceneStyle: { backgroundColor: 'transparent' } }} tabBar={({ state, navigateToTab }) => <Dock items={items} active={items.findIndex((x) => x.key === state.routes[state.index]?.name)} onSelect={(i) => { const route = state.routes.find((x) => x.name === items[i]?.key); if (route) navigateToTab(route.key); }} />}>
      {items.map((x) => <Tabs.Screen key={x.key} name={x.key} />)}
    </Tabs>
    </>
  );
}
