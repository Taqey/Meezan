import { useState } from 'react';
import { BottomSheet } from '@/components/ui/BottomSheet';
import { Field } from '@/components/ui/Field';
import { Group } from '@/components/ui/Group';
import { Hint } from '@/components/ui/Hint';
import { Load } from '@/components/ui/Load';
import { Logo } from '@/components/ui/Logo';
import { Row } from '@/components/ui/Row';
import type { Subject, SubjectKind } from '@/lib/market/Subject';
import { useSubjectList } from '@/lib/market/useSubjects';
import { useSettled } from '@/lib/motion/useSettled';
import { useLocale } from '@/providers/useLocale';

interface SubjectSheetProps {
  kind: SubjectKind;
  open: boolean;
  /** Already chosen, so it is not offered again. */
  without?: string;
  onClose(): void;
  onPick(subject: Subject): void;
}

/** Search for one stock or fund. */
export function SubjectSheet({ kind, open, without, onClose, onPick }: SubjectSheetProps) {
  const { t } = useLocale();
  const [text, setText] = useState('');
  const list = useSubjectList(kind, useSettled(text.trim()), open);
  return (
    <BottomSheet open={open} onClose={onClose} title={t(kind === 'stock' ? 'subject.stock' : 'subject.fund')} tall>
      <Field testID="subject-search" label={t('subject.search')} value={text} onChange={setText} returnKeyType="search" />
      <Load query={list}>
        {(items) => {
          const shown = items.filter((x) => x.code !== without);
          return shown.length
            ? <Group style={{ marginTop: 12 }}>{shown.map((x) => <Row key={x.code} testID={`subject-${x.code}`} icon={<Logo path={x.logo} name={kind === 'stock' ? x.code : x.name} />} title={x.name} note={x.code} chevron={false} onPress={() => { onPick(x); setText(''); onClose(); }} />)}</Group>
            : <Hint center text={t('markets.noResult')} />;
        }}
      </Load>
    </BottomSheet>
  );
}
