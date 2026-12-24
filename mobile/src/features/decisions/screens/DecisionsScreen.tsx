import { router } from 'expo-router';
import { View } from 'react-native';
import { Group } from '@/components/ui/Group';
import { Heading } from '@/components/ui/Heading';
import { IconTile } from '@/components/ui/icons/IconTile';
import { Later } from '@/components/ui/Later';
import { Row } from '@/components/ui/Row';
import { TabScreen } from '@/components/ui/TabScreen';
import { Txt } from '@/components/ui/Txt';
import { useLocale } from '@/providers/useLocale';
import { toolGroups, toolPages } from '../hooks/toolList';

export function DecisionsScreen() {
  const { t } = useLocale();
  const pages = (group: 'check' | 'duty') => toolPages.filter((g) => g.key === group).flatMap((g) => g.pages.map((p) => <Row key={p.key} testID={`open-${p.key}`} icon={<IconTile kind={p.key} />} title={t(`${p.key}.title`)} note={t(`${p.key}.note`)} onPress={() => router.push(p.href)} />));
  const group = (g: (typeof toolGroups)[number]) => (
    <View key={g.key}>
      <Heading title={t(`decisions.group.${g.key}`)} />
      <Group>{g.tools.map((tool) => <Row key={tool} testID={`tool-${tool}`} icon={<IconTile kind={tool} />} title={t(`tool.${tool}`)} note={t(`tool.${tool}.note`)} onPress={() => router.push(`/decide/${tool}`)} />)}{g.key === 'duty' ? pages('duty') : null}</Group>
    </View>
  );
  return (
    <TabScreen tab={3} title={t('dock.decisions')}>
      <Txt style={{ marginBottom: 4 }}>{t('decisions.note')}</Txt>
      {toolGroups.slice(0, 2).map(group)}
      <Later>
        {toolGroups.slice(2).map(group)}
        <Heading title={t('decisions.group.check')} />
        <Group>{pages('check')}</Group>
      </Later>
    </TabScreen>
  );
}
