import { View } from 'react-native';
import { Card } from '@/components/ui/Card';
import { Heading } from '@/components/ui/Heading';
import { Txt } from '@/components/ui/Txt';
import { useLocale } from '@/providers/useLocale';

/** What the fund is, in a sentence. */
export function FundStory({ text }: { text: string }) {
  const { t } = useLocale();
  return (
    <View testID="fund-story">
      <Heading title={t('fund.about')} />
      <Card style={{ marginTop: 0, paddingVertical: 16 }}><Txt size={16} line={1.7}>{text}</Txt></Card>
    </View>
  );
}
