import { View } from 'react-native';
import { TabScreen } from '@/components/ui/TabScreen';
import { Trouble } from '@/components/ui/Trouble';
import { useHome } from '@/lib/queries/useHome';
import { HomeBones } from '../components/HomeBones';
import { HomeSetup } from '../components/HomeSetup';
import { ReadyHome } from '../components/ReadyHome';

export function HomeScreen() {
  const home = useHome();
  if (home.data) return home.data.ready ? <ReadyHome home={home.data} /> : <HomeSetup pending={home.data.pending} />;
  if (home.isError) return <TabScreen tab={0}><View style={{ height: 40 }} /><Trouble error={home.error} retry={() => void home.refetch()} /></TabScreen>;
  return <HomeBones />;
}
