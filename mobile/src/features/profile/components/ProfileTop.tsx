import type { AccountDto } from '@meezan/core/contracts/account/AccountDto';
import { View } from 'react-native';
import { Txt } from '@/components/ui/Txt';
import { useTheme } from '@/providers/useTheme';

/** The first letter stands for a photo. */
export function ProfileTop({ account: { email, details } }: { account: AccountDto }) {
  const { c } = useTheme();
  if (!details) return null;
  return (
    <View style={{ flexDirection: 'row', alignItems: 'center', gap: 14, marginTop: 4 }}>
      <View aria-hidden style={{ width: 72, height: 72, borderRadius: 72, backgroundColor: c.accent, alignItems: 'center', justifyContent: 'center' }}>
        <Txt size={34} weight="display" align="center" color="onAccent" maxFontSizeMultiplier={1}>{Array.from(details.firstName)[0]?.toUpperCase() ?? ''}</Txt>
      </View>
      <View style={{ flex: 1, minWidth: 0 }}>
        <Txt accessibilityRole="header" size={24} weight="display">{`${details.firstName} ${details.lastName}`}</Txt>
        <Txt size={15} color="muted">{email}</Txt>
      </View>
    </View>
  );
}
