import { Share, View } from 'react-native';
import { Btn } from '@/components/ui/Btn';
import { Header } from '@/components/ui/Header';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Ltr } from '@/components/ui/Ltr';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Txt } from '@/components/ui/Txt';
import { goBack } from '@/lib/nav/goBack';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';

/** Shown once, with no way back but "saved". */
export function RecoveryCodes({ codes }: { codes: readonly string[] }) {
  const { t } = useLocale();
  const { c } = useTheme();
  const share = () => { Share.share({ message: codes.join('\n') }).catch(() => toast(t('download.failed'))); };
  return (
    <Screen testID="recovery" header={<Header />} footer={<Btn testID="saved" title={t('twofa.saved')} onPress={() => { goBack(); toast(t('twofa.isOn')); }} />}>
      <Title title={t('twofa.recovery')} note={t('twofa.recoveryNote')} />
      <Ltr style={{ flexDirection: 'row', flexWrap: 'wrap', gap: 12, marginTop: 20 }}>
        {codes.map((code) => <View key={code} style={{ flexBasis: '45%', flexGrow: 1, minHeight: 52, borderRadius: 16, backgroundColor: c.surface, alignItems: 'center', justifyContent: 'center' }}><Txt selectable weight="display" align="center">{code}</Txt></View>)}
      </Ltr>
      <LinkBtn title={t('twofa.share')} onPress={share} style={{ marginTop: 14, alignSelf: 'center' }} />
    </Screen>
  );
}
