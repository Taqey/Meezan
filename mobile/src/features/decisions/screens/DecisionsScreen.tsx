import { router } from 'expo-router';
import { useState } from 'react';
import { View } from 'react-native';
import { TourSpot } from '@/components/tour/TourSpot';
import { Btn } from '@/components/ui/Btn';
import { Field } from '@/components/ui/Field';
import { Group } from '@/components/ui/Group';
import { IconTile } from '@/components/ui/icons/IconTile';
import { Row } from '@/components/ui/Row';
import { TabScreen } from '@/components/ui/TabScreen';
import { Txt } from '@/components/ui/Txt';
import { searchWords } from '@/lib/search/searchWords';
import { useLocale } from '@/providers/useLocale';
import { ToolRows } from '../components/ToolRows';
import { useToolMenu } from '../hooks/useToolMenu';
import type { ToolGroup } from '../hooks/useToolMenu';

/** The root shows categories only. Tools appear inside one of them, or while searching. */
export function DecisionsScreen() {
  const { t } = useLocale();
  const menu = useToolMenu();
  const [text, setText] = useState('');
  const words = searchWords(text);
  const found = words.length ? menu.flatMap((g) => g.tools).filter((x) => words.every((w) => x.words.includes(w))) : [];
  const open = (g: ToolGroup) => router.push(g.tools.length === 1 && g.tools[0] ? g.tools[0].href : `/decide/group/${g.key}`);
  return (
    <TabScreen tab={3} title={t('dock.decisions')}>
      <View style={{ marginBottom: 12 }}><Field testID="search-tools" label={t('decisions.search')} value={text} onChange={setText} returnKeyType="search" /></View>
      {!words.length ? (
        <TourSpot name="tools"><Group>{menu.map((g) => <Row key={g.key} tall testID={`group-${g.key}`} icon={<IconTile kind={g.icon} />} title={g.title} note={g.note} onPress={() => open(g)} />)}</Group></TourSpot>
      ) : found.length ? <ToolRows tools={found} /> : (
        <View testID="no-tool" style={{ paddingVertical: 20, gap: 12 }}>
          <Txt size={19} weight="semibold">{t('decisions.noResult')}</Txt>
          <Btn kind="second" title={t('markets.clearSearch')} onPress={() => setText('')} />
        </View>
      )}
    </TabScreen>
  );
}
