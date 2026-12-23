import { TabScreen } from '@/components/ui/TabScreen';
import { useLocale } from '@/providers/useLocale';
export default function Soon() { const { t } = useLocale(); return <TabScreen tab={2} title={t('dock.expenses')}>{null}</TabScreen>; }
