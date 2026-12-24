import { Tabs } from 'expo-router/js-tabs';
import { Dock } from '@/components/ui/Dock';
import type { DockItem } from '@/components/ui/Dock';
import { HoldTheme } from '@/providers/HoldTheme';
import { useLocale } from '@/providers/useLocale';

export default function TabsLayout() {
  const { t } = useLocale();
  const items: readonly DockItem[] = [
    { key: 'home', title: t('dock.home'), icon: 'home' }, { key: 'assistant', title: t('dock.assistant'), icon: 'compass' }, { key: 'expenses', title: t('dock.expenses'), icon: 'wallet-tab' },
    { key: 'decisions', title: t('dock.decisions'), icon: 'fork' }, { key: 'markets', title: t('dock.markets'), icon: 'chart' },
  ];
  return (
    <Tabs screenLayout={({ children }) => <HoldTheme>{children}</HoldTheme>} screenOptions={{ headerShown: false, sceneStyle: { backgroundColor: 'transparent' } }} tabBar={({ state, navigateToTab }) => <Dock items={items} active={items.findIndex((x) => x.key === state.routes[state.index]?.name)} onSelect={(i) => { const route = state.routes.find((x) => x.name === items[i]?.key); if (route) navigateToTab(route.key); }} />}>
      {items.map((x) => <Tabs.Screen key={x.key} name={x.key} />)}
    </Tabs>
  );
}
