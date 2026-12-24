import { useLocalSearchParams } from 'expo-router';
import { View } from 'react-native';
import { Header } from '@/components/ui/Header';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { ToolRows } from '../components/ToolRows';
import { useToolMenu } from '../hooks/useToolMenu';

/** The tools of one category. */
export function ToolGroupScreen() {
  const { t } = useLocale();
  const { group } = useLocalSearchParams<{ group: string }>();
  const here = useToolMenu().find((g) => g.key === group);
  return (
    <Screen testID="tool-group" header={<Header onBack={goBack} />}>
      <Title title={here?.title ?? t('dock.decisions')} note={here?.note} />
      <View style={{ marginTop: 16 }}><ToolRows tools={here?.tools ?? []} /></View>
    </Screen>
  );
}
