import { Redirect, useLocalSearchParams } from 'expo-router';
import { useState } from 'react';
import { Disclosure } from '@/components/ui/Disclosure';
import { Group } from '@/components/ui/Group';
import { Header } from '@/components/ui/Header';
import { Heading } from '@/components/ui/Heading';
import { Hint } from '@/components/ui/Hint';
import { Row } from '@/components/ui/Row';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Wizard } from '@/components/wizard/Wizard';
import type { Answers } from '@/components/wizard/Wizard';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { AdviceCard } from '../components/AdviceCard';
import { ResultPanel } from '../components/ResultPanel';
import { useToolInputs } from '../hooks/toolInputsStore';
import type { ToolInputs } from '../hooks/toolInputsStore';
import { toolGroups } from '../hooks/toolList';
import type { ToolKey } from '../hooks/toolList';
import { useMyMoney } from '@/lib/queries/useMyMoney';
import { useBorrowAdvice } from '../hooks/useBorrowAdvice';
import { useToolQuestions } from '../hooks/useToolQuestions';
import { useToolResult } from '../hooks/useToolResult';

const toInputs = (a: Answers): ToolInputs => Object.fromEntries(Object.entries(a).map(([key, value]) => [key, Number(value ?? 0)]));

const known = (tool: string | undefined): tool is ToolKey => toolGroups.some((g) => (g.tools as readonly string[]).includes(tool ?? ''));

/** An old link can name a tool that is gone. */
export function ToolScreen() {
  const { tool } = useLocalSearchParams<{ tool: string }>();
  return known(tool) ? <Tool tool={tool} /> : <Redirect href="/decisions" />;
}

/** One template for all the tools: questions first, then the result with every number a tap away. */
function Tool({ tool }: { tool: ToolKey }) {
  const { t } = useLocale();
  const my = useMyMoney();
  const form = useToolQuestions(tool, my);
  const result = useToolResult(my);
  const { inputs: saved, save } = useToolInputs();
  const [editing, setEditing] = useState<string | null>(null);
  const answers = saved[tool];
  const inputs = answers && { ...answers, ...form.constants() };
  const title = t(`tool.${tool}`);
  const adviceOf = useBorrowAdvice(my);
  const advice = inputs ? adviceOf(tool, inputs) : null;
  if (!inputs) return <Wizard key={my.assumptions ? 'ready' : 'waiting'} context={title} questions={form.questions} initial={form.initial()} onExit={goBack} onDone={(a) => save(tool, toInputs(a))} />;
  if (editing) return <Wizard context={title} questions={form.questions} initial={inputs} only={editing} onExit={() => setEditing(null)} onDone={(a) => { save(tool, toInputs(a)); setEditing(null); }} />;
  return (
    <Screen testID="tool-page" header={<Header onBack={goBack} />}>
      <Title title={title} size={28} />
      <ResultPanel result={result(tool, inputs)} />
      {advice ? <AdviceCard advice={advice} my={my} /> : null}
      <Heading title={t('decisions.yours')} />
      <Group>{form.fields(inputs).map((f) => <Row key={f.key} testID={`input-${f.key}`} title={form.label(f)} value={form.text(f, inputs)} onPress={() => setEditing(f.key)} />)}</Group>
      <Disclosure title={t('common.howComputed')}>{t(`tool.${tool}.how`)}</Disclosure>
      {form.standsOn.map((text) => <Hint key={text} text={text} />)}
      <Hint text={t('decisions.foot')} />
    </Screen>
  );
}
