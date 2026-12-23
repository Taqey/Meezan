import { TabScreen } from '@/components/ui/TabScreen';
import { useLocale } from '@/providers/useLocale';
export default function Soon() { const { t } = useLocale(); return <TabScreen tab={3} title={t('dock.decisions')}>{null}</TabScreen>; }
