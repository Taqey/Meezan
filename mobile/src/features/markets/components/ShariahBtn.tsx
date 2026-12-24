import type { ShariahState } from '@meezan/core/contracts/market/ShariahState';
import { View } from 'react-native';
import { Group } from '@/components/ui/Group';
import { Icon } from '@/components/ui/icons/Icon';
import { IconTile } from '@/components/ui/icons/IconTile';
import { Tap } from '@/components/ui/Tap';
import { Txt } from '@/components/ui/Txt';
import { useLocale } from '@/providers/useLocale';

const COLOR = { compliant: 'positive', nonCompliant: 'negative', unknown: 'muted' } as const;

interface ShariahBtnProps {
  state: ShariahState;
  text: string;
  /** Said instead of opening the reasons, for a company with its own Shariah board. */
  settled?: string;
  onPress(): void;
}

/** The verdict beside the title, or under it when there is no room. Its reasons open in a sheet. */
export function ShariahBtn({ state, text, settled, onPress }: ShariahBtnProps) {
  const { t } = useLocale();
  const note = settled ?? t('stock.shariahNote');
  return (
    <Group style={{ marginTop: 12 }}>
      <Tap testID="shariah" onPress={onPress} disabled={settled !== undefined} scale={0.99} label={`${t('stock.shariah')}: ${text}. ${note}`} style={{ flexDirection: 'row', alignItems: 'center', gap: 12, minHeight: 70, paddingVertical: 10, paddingHorizontal: 14 }}>
        <IconTile kind="shariah" />
        <View style={{ flex: 1, minWidth: 0 }}>
          <View style={{ flexDirection: 'row', flexWrap: 'wrap', alignItems: 'baseline', justifyContent: 'space-between', columnGap: 12 }}>
            <Txt size={18} weight="semibold" line={1.4}>{t('stock.shariah')}</Txt>
            <Txt size={16} weight="semibold" color={COLOR[state as keyof typeof COLOR] ?? 'muted'}>{text}</Txt>
          </View>
          <Txt size={15} color="muted" line={1.4}>{note}</Txt>
        </View>
        {settled === undefined ? <Icon name="chevron" size={18} color="muted" flip /> : null}
      </Tap>
    </Group>
  );
}
