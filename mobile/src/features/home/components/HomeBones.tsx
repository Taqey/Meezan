import { View } from 'react-native';
import { Bone } from '@/components/ui/Bone';
import { TabScreen } from '@/components/ui/TabScreen';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';

/** Same boxes and heights as the loaded home. */
export function HomeBones() {
  const { c } = useTheme();
  const { t } = useLocale();
  return (
    <TabScreen tab={0} top={<View style={{ height: 520, backgroundColor: c.panel, borderBottomLeftRadius: 36, borderBottomRightRadius: 36, marginBottom: 16 }} />}>
      <View accessible accessibilityLabel={t('common.loading')} testID="loading" style={{ gap: 12 }}><Bone height={76} /><Bone height={210} radius={24} /><Bone height={110} /></View>
    </TabScreen>
  );
}
