import { Redirect, useLocalSearchParams } from 'expo-router';
import { useState } from 'react';
import { Disclosure } from '@/components/ui/Disclosure';
import { Group } from '@/components/ui/Group';
import { Header } from '@/components/ui/Header';
import { Heading } from '@/components/ui/Heading';
import { Hint } from '@/components/ui/Hint';
import { ListBones } from '@/components/ui/ListBones';
import { Row } from '@/components/ui/Row';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Trouble } from '@/components/ui/Trouble';
import { Wizard } from '@/components/wizard/Wizard';
import type { Answers } from '@/components/wizard/Wizard';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { AdviceCard } from '../components/AdviceCard';
import { ResultPanel } from '../components/ResultPanel';
import { useToolInputs } from '../hooks/toolInputsStore';
import { toolGroups } from '../hooks/toolList';
import type { ToolKey } from '../hooks/toolList';
import { useAssumptions } from '@/lib/queries/useAssumptions';
import { useMyMoney } from '@/lib/queries/useMyMoney';
import { useBorrowAdvice } from '../hooks/useBorrowAdvice';
import { useToolQuestions } from '../hooks/useToolQuestions';
import { useToolResult } from '../hooks/useToolResult';

const known = (tool: string | undefined): tool is ToolKey => toolGroups.some((g) => (g.tools as readonly string[]).includes(tool ?? ''));

/** An old link can name a tool that is gone or closed. */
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
  const title = t(`tool.${tool}`);
  const adviceOf = useBorrowAdvice(my);
  const rates = useAssumptions();
  // The constants are part of the answer, so nothing is worked out before they arrive.
  if (!rates.data) return <Screen header={<Header onBack={goBack} />}>{rates.isError ? <Trouble error={rates.error} retry={() => void rates.refetch()} /> : <ListBones title figure />}</Screen>;

  const answers = saved[tool] ?? {};
  const missing = form.missing(answers);
  const inputs = form.read(answers);
  const keep = (a: Answers) => { save(tool, form.keep(a)); setEditing(null); };
  if (missing.length === form.questions(answers).length) return <Wizard key={my.settled ? 'ready' : 'waiting'} context={title} questions={form.questions} initial={form.initial()} onExit={goBack} onDone={keep} />;
  const next = missing[0]?.key;
  // Answers kept by an older version of the tool can lack one it asks now; only that one is asked.
  if (next) return <Wizard key={next} context={title} questions={form.questions} initial={{ ...form.initial(), ...answers }} only={next} onExit={goBack} onDone={(a) => { const { [next]: value } = a; save(tool, { ...answers, [next]: Number(value ?? 0) }); }} />;
  if (editing) return <Wizard context={title} questions={form.editable} initial={inputs} only={editing} onExit={() => setEditing(null)} onDone={keep} />;
  const advice = adviceOf(tool, inputs);
  return (
    <Screen testID="tool-page" header={<Header onBack={goBack} />}>
      <Title title={title} size={28} />
      <ResultPanel result={result(tool, inputs)} />
      {advice ? <AdviceCard advice={advice} /> : null}
      <Heading title={t('decisions.yours')} />
      <Group>{form.fields(inputs).map((f) => <Row key={f.key} testID={`input-${f.key}`} title={form.label(f)} value={form.text(f, inputs)} onPress={() => setEditing(f.key)} />)}</Group>
      <Disclosure title={t('common.howComputed')}>{t(`tool.${tool}.how`)}</Disclosure>
      {form.standsOn(inputs).map((text) => <Hint key={text} text={text} />)}
      <Hint text={t('decisions.foot')} />
    </Screen>
  );
}
