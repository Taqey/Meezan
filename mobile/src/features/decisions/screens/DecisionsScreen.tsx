import { router } from 'expo-router';
import { View } from 'react-native';
import { Group } from '@/components/ui/Group';
import { Heading } from '@/components/ui/Heading';
import { IconTile } from '@/components/ui/icons/IconTile';
import { Row } from '@/components/ui/Row';
import { TabScreen } from '@/components/ui/TabScreen';
import { Txt } from '@/components/ui/Txt';
import { useLocale } from '@/providers/useLocale';
import { toolGroups } from '../hooks/toolList';

export function DecisionsScreen() {
  const { t } = useLocale();
  return (
    <TabScreen tab={3} title={t('dock.decisions')}>
      <Txt style={{ marginBottom: 4 }}>{t('decisions.note')}</Txt>
      {toolGroups.map((g) => (
        <View key={g.key}>
          <Heading title={t(`decisions.group.${g.key}`)} />
          <Group>{g.tools.map((tool) => <Row key={tool} testID={`tool-${tool}`} icon={<IconTile kind={tool} />} title={t(`tool.${tool}`)} note={t(`tool.${tool}.note`)} onPress={() => router.push(`/decide/${tool}`)} />)}</Group>
        </View>
      ))}
    </TabScreen>
  );
}
