import { View } from 'react-native';
import { Panel } from '@/components/ui/Panel';
import { PanelFact } from '@/components/ui/PanelFact';
import { RollingNumber } from '@/components/ui/RollingNumber';
import { Txt } from '@/components/ui/Txt';
import type { ToolResult } from '../hooks/toolResult';

/** The answer on top of every tool. */
export function ResultPanel({ result: r }: { result: ToolResult }) {
  const color = r.plain ? 'onPanel' : r.bad ? 'figureDown' : 'figureUp';
  return (
    <Panel>
      <View accessibilityLiveRegion="polite" testID="tool-result">
        <Txt weight="semibold" color="onPanel">{r.title}</Txt>
        {r.answer ? <Txt size={44} weight="display" color={color} line={1.5}>{r.answer}</Txt> : <RollingNumber value={r.suffix ? (r.value ?? 0) : Math.round(r.value ?? 0)} suffix={r.suffix} size={72} color={color} />}
        {r.unit ? <Txt color="panelMuted">{r.unit}</Txt> : null}
        {r.note ? <Txt color="panelMuted">{r.note}</Txt> : null}
      </View>
      {r.facts.length ? <View style={{ marginTop: 10 }}>{r.facts.map(([title, value]) => <PanelFact key={title} title={title} value={value} />)}</View> : null}
    </Panel>
  );
}
