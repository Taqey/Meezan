import { View } from 'react-native';
import { useLocale } from '@/providers/useLocale';
import { Bone } from './Bone';
import { Spinner } from './Spinner';

/** The usual loading shape: a subtle brand spinner with a title, an optional big number, then rows of the real height. */
export function ListBones({ rows = 4, rowHeight = 70, figure, title }: { rows?: number; rowHeight?: number; figure?: boolean; title?: boolean }) {
  const { t } = useLocale();
  return (
    <View accessible accessibilityLabel={t('common.loading')} accessibilityState={{ busy: true }} testID="loading" style={{ gap: 14 }}>
      <View style={{ flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', gap: 12 }}>
        {title ? <Bone width="62%" height={40} radius={12} /> : <View />}
        <Spinner color="accent" size={22} />
      </View>
      {figure ? <Bone width="48%" height={72} radius={16} /> : null}
      <Bone height={rows * rowHeight} />
    </View>
  );
}
