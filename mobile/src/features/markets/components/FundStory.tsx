import { useState } from 'react';
import { View } from 'react-native';
import { Card } from '@/components/ui/Card';
import { Heading } from '@/components/ui/Heading';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Txt } from '@/components/ui/Txt';
import { useLocale } from '@/providers/useLocale';

const SHOWN = 2;
const isQuestion = (text: string) => /[؟?]$/.test(text);

/** The description, paragraph by paragraph. The first two show; the rest opens in place. */
export function FundStory({ text }: { text: string }) {
  const { t } = useLocale();
  const [open, setOpen] = useState(false);
  const all = text.split(/\n+/).map((x) => x.trim()).filter(Boolean);
  const rest = all.length > SHOWN + 1;
  return (
    <View testID="fund-story">
      <Heading title={t('fund.about')} />
      <Card style={{ marginTop: 0, paddingVertical: 16 }}>
        <View style={{ gap: 12 }}>{(rest && !open ? all.slice(0, SHOWN) : all).map((x) => <Txt key={x} size={16} line={1.7} weight={isQuestion(x) ? 'semibold' : undefined}>{x}</Txt>)}</View>
        {rest ? <LinkBtn title={t(open ? 'fund.about.less' : 'fund.about.more')} size={16} onPress={() => setOpen(!open)} style={{ alignSelf: 'flex-start', marginTop: 4, paddingHorizontal: 0 }} /> : null}
      </Card>
    </View>
  );
}
