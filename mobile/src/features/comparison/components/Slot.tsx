import { View } from 'react-native';
import { Bone } from '@/components/ui/Bone';
import { Icon } from '@/components/ui/icons/Icon';
import { Logo } from '@/components/ui/Logo';
import { Tap } from '@/components/ui/Tap';
import { Txt } from '@/components/ui/Txt';
import type { Subject, SubjectKind } from '@/lib/market/Subject';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';

interface SlotProps {
  at: 0 | 1;
  kind: SubjectKind;
  code?: string;
  subject?: Subject;
  onPress(): void;
}

/** One side of the comparison. */
export function Slot({ at, kind, code, subject, onPress }: SlotProps) {
  const { c } = useTheme();
  const { t } = useLocale();
  const empty = t(kind === 'stock' ? 'subject.stock' : 'subject.fund');
  return (
    <Tap onPress={onPress} testID={`slot-${at}`} label={subject ? `${subject.name}، ${t('common.edit')}` : empty} style={{ flex: 1, minWidth: 0, minHeight: 124, borderRadius: 24, backgroundColor: c.surface, padding: 12, alignItems: 'center', justifyContent: 'center', gap: 6 }}>
      {subject ? <Logo path={subject.logo} name={kind === 'stock' ? subject.code : subject.name} /> : code ? <Bone width={40} height={40} radius={11} /> : <View style={{ width: 40, height: 40, borderRadius: 40, backgroundColor: c.raised, alignItems: 'center', justifyContent: 'center' }}><Icon name="plus" size={20} /></View>}
      <Txt size={16} weight="semibold" align="center" line={1.35}>{subject?.name ?? code ?? empty}</Txt>
      {subject ? <Txt size={14} color="muted" align="center">{subject.code}</Txt> : null}
    </Tap>
  );
}
