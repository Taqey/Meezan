import { View } from 'react-native';
import { passwordRules } from '@/lib/profile/validators';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { Txt } from './Txt';

/** What the password still needs, checked while typing. */
export function PasswordRules({ value }: { value: string }) {
  const { c } = useTheme();
  const { t } = useLocale();
  return (
    <View style={{ flexDirection: 'row', flexWrap: 'wrap', columnGap: 14, rowGap: 4, marginTop: 8 }}>
      {passwordRules.map(({ key, test }) => {
        const done = test(value);
        const rule = t(`password.rule.${key}`);
        return (
          <View key={key} accessible accessibilityLabel={done ? t('password.ruleDone', { rule }) : rule} style={{ flexDirection: 'row', alignItems: 'center', gap: 6 }}>
            <View style={{ width: 14, height: 14, borderRadius: 14, borderWidth: done ? 0 : 2, borderColor: c.line, backgroundColor: done ? c.accent : 'transparent' }} />
            <Txt size={15} weight={done ? 'semibold' : 'medium'} color={done ? 'positive' : 'muted'}>{rule}</Txt>
          </View>
        );
      })}
    </View>
  );
}
