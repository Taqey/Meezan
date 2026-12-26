import { useState } from 'react';
import { View } from 'react-native';
import { BottomSheet } from '@/components/ui/BottomSheet';
import { Btn } from '@/components/ui/Btn';
import { Txt } from '@/components/ui/Txt';
import { QuestionScreen } from '@/components/wizard/QuestionScreen';
import { useSetupFlow } from '@/lib/money/useSetupFlow';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';

const odd = (amount: number) => amount < 1500 || amount > 1_000_000;

/** The first time a salaried user writes the money that arrived, and it is recorded as it is. Later this only edits the usual amount. */
export function SetupIncomeScreen() {
  const { t } = useLocale();
  const flow = useSetupFlow();
  const [asked, setAsked] = useState<number | null>(null);
  const salary = flow.kinds.includes('salary');
  const business = flow.kinds.length === 1 && flow.kinds[0] === 'business';
  const first = salary && flow.firstTime;
  const title = t(first ? 'setup.income.gotTitle' : salary ? 'setup.income.title' : business ? 'setup.income.businessTitle' : 'setup.income.lowTitle');
  const baseNote = t(first ? 'setup.income.gotNote' : salary ? 'setup.income.note' : business ? 'setup.income.businessNote' : 'setup.income.lowNote');
  const note = flow.firstTime ? baseNote : `${baseNote} ${t('setup.income.editClarify')}`;
  const save = (amount: number) => { setAsked(null); void (first ? flow.receive(amount) : flow.submit({ usualIncome: amount })); };
  return (
    <>
      <QuestionScreen
        key={flow.setup ? 'ready' : 'waiting'} question={{ key: 'income', kind: 'amount', title, note, unit: first ? undefined : t('common.poundsMonth'), quick: [8000, 15000, 25000, 40000] }} value={flow.setup?.usualIncome} end={flow.later}
        submit={flow.firstTime ? undefined : t('common.save')} phase={flow.busy ? 'busy' : 'idle'} onBack={goBack} onAnswer={(value) => { const amount = Number(value); if (odd(amount)) setAsked(amount); else save(amount); }}
      />
      <BottomSheet open={asked !== null} bare onClose={() => setAsked(null)} title={t(first ? 'setup.income.oddGot' : 'setup.income.odd', { amount: asked ?? 0 })}>
        {first ? null : <Txt style={{ marginBottom: 18 }}>{t('setup.income.oddNote')}</Txt>}
        <View style={{ gap: 10 }}>
          <Btn title={t('setup.income.oddEdit')} onPress={() => setAsked(null)} />
          <Btn kind="second" title={t('setup.income.oddOk')} onPress={() => save(asked ?? 0)} />
        </View>
      </BottomSheet>
    </>
  );
}
