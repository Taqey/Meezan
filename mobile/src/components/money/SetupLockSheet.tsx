import type { SetupStep } from '@meezan/core/contracts/money/SetupStep';
import { router } from 'expo-router';
import { View } from 'react-native';
import { setupRoute } from '@/lib/money/setupRoute';
import { useLocale } from '@/providers/useLocale';
import { BottomSheet } from '../ui/BottomSheet';
import { Btn } from '../ui/Btn';
import { LinkBtn } from '../ui/LinkBtn';
import { Txt } from '../ui/Txt';

/** Recording opens after the basics; this says why. */
export function SetupLockSheet({ open, onClose, pending }: { open: boolean; onClose(): void; pending: readonly SetupStep[] }) {
  const { t } = useLocale();
  return (
    <BottomSheet open={open} onClose={onClose} bare title={t('home.lock.title')}>
      <Txt style={{ marginBottom: 16 }}>{t('home.lock.note')}</Txt>
      <View style={{ gap: 10 }}>
        <Btn title={t('common.continue')} onPress={() => { onClose(); router.push(setupRoute(pending)); }} />
        <LinkBtn title={t('common.later')} onPress={onClose} />
      </View>
    </BottomSheet>
  );
}
