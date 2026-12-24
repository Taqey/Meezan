import { Group } from '@/components/ui/Group';
import { IconTile } from '@/components/ui/icons/IconTile';
import { Logo } from '@/components/ui/Logo';
import { Row } from '@/components/ui/Row';
import type { Subject, SubjectKind } from '@/lib/market/Subject';
import { useLocale } from '@/providers/useLocale';

/** What was chosen; tapping changes it. */
export function SubjectRow({ kind, subject, onPress }: { kind: SubjectKind; subject?: Subject; onPress(): void }) {
  const { t } = useLocale();
  return (
    <Group style={{ marginTop: 14 }}>
      <Row tall testID="choose-subject" icon={subject ? <Logo path={subject.logo} name={kind === 'stock' ? subject.code : subject.name} /> : <IconTile kind={kind === 'stock' ? 'stocks' : 'funds'} />} title={subject?.name ?? t(kind === 'stock' ? 'subject.stock' : 'subject.fund')} note={subject ? t('subject.change', { code: subject.code }) : undefined} onPress={onPress} />
    </Group>
  );
}
