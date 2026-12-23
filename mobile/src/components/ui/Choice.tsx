import { Txt } from './Txt';
import { ChoiceBox } from './ChoiceBox';

interface ChoiceProps {
  on: boolean;
  title: string;
  note?: string;
  many?: boolean;
  onPress(): void;
}

/** A full-width answer. */
export function Choice({ on, title, note, many, onPress }: ChoiceProps) {
  const color = on ? 'onPrimary' : 'text';
  return (
    <ChoiceBox on={on} onPress={onPress} many={many} label={note ? `${title}. ${note}` : title} style={{ minHeight: 78, paddingVertical: 12 }}>
      <Txt size={18} weight="display" color={color}>{title}</Txt>
      {note ? <Txt size={15.5} color={color} style={{ opacity: 0.8 }}>{note}</Txt> : null}
    </ChoiceBox>
  );
}
