import type { ReactNode } from 'react';
import { View } from 'react-native';
import { useLocale } from '@/providers/useLocale';
import { Icon } from './icons/Icon';
import { Tap } from './Tap';

interface HeaderProps {
  onBack?: () => void;
  middle?: ReactNode;
  end?: ReactNode;
}

/** Back on the reading side, progress in the middle, one quiet action at the end. */
export function Header({ onBack, middle, end }: HeaderProps) {
  const { t } = useLocale();
  return (
    <View style={{ flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', minHeight: 52, marginBottom: 6 }}>
      {onBack ? (
        <Tap onPress={onBack} label={t('common.back')} testID="back" style={{ width: 48, height: 48, borderRadius: 24, marginStart: -12, alignItems: 'center', justifyContent: 'center' }}>
          <Icon name="back" size={26} flip />
        </Tap>
      ) : <View>{middle}</View>}
      {onBack ? middle : null}
      {end ?? <View style={{ width: 36 }} />}
    </View>
  );
}
