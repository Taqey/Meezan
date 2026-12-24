import type { ErrorBoundaryProps } from 'expo-router';
import { AppProviders } from '@/providers/AppProviders';
import { useLocale } from '@/providers/useLocale';
import { Btn } from './ui/Btn';
import { Screen } from './ui/Screen';
import { Title } from './ui/Title';

/** Shown instead of a blank screen when something breaks. It brings its own providers because the tree above is gone. */
export function CrashScreen({ retry }: ErrorBoundaryProps) {
  return <AppProviders><Message retry={retry} /></AppProviders>;
}

function Message({ retry }: Pick<ErrorBoundaryProps, 'retry'>) {
  const { t } = useLocale();
  return <Screen testID="crash" footer={<Btn testID="retry" title={t('state.retry')} onPress={() => void retry()} />}><Title title={t('crash.title')} note={t('crash.note')} /></Screen>;
}
