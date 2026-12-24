import { Share, View } from 'react-native';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Ltr } from '@/components/ui/Ltr';
import { Txt } from '@/components/ui/Txt';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';

const bare = (key: string) => key.replace(/\s/g, '');

/** Read in groups of four that wrap inside the box, copied as one word. */
export function SecretKey({ value }: { value: string }) {
  const { t } = useLocale();
  const plain = bare(value);
  const copy = () => { Share.share({ message: plain }).catch(() => toast(t('download.failed'))); };
  return (
    <View style={{ alignItems: 'center', alignSelf: 'stretch' }}>
      <Ltr testID="key" accessible accessibilityLabel={plain.split('').join(' ')} style={{ flexDirection: 'row', flexWrap: 'wrap', justifyContent: 'center', columnGap: 12, alignSelf: 'stretch' }}>
        {(plain.match(/.{1,4}/g) ?? []).map((group, i) => <Txt key={i} size={20} weight="display">{group}</Txt>)}
      </Ltr>
      <LinkBtn testID="copy-key" title={t('twofa.copy')} onPress={copy} />
    </View>
  );
}
