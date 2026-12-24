import type { NoticeDto } from '@meezan/core/contracts/account/NoticeDto';
import { router } from 'expo-router';
import { Group } from '@/components/ui/Group';
import { Header } from '@/components/ui/Header';
import { HiddenBanner } from '@/components/ui/HiddenBanner';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Load } from '@/components/ui/Load';
import { Row } from '@/components/ui/Row';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Txt } from '@/components/ui/Txt';
import { useDividendNews } from '@/lib/dividends/useDividendNews';
import { useLocale } from '@/providers/useLocale';
import { DividendRow } from '../components/DividendRow';
import { useNoticeText } from '../hooks/useNoticeText';
import { useNotices } from '../hooks/useNotices';
import { goBack } from '@/lib/nav/goBack';

const LINKS: Record<NoticeDto['link'], '/commitments' | '/home' | '/month' | '/markets/favourites'> = { commitments: '/commitments', home: '/home', month: '/month', market: '/markets/favourites' };

export function NoticesScreen() {
  const { t } = useLocale();
  const query = useNotices();
  const words = useNoticeText();
  const news = useDividendNews();
  const open = (n: NoticeDto) => { const to = LINKS[n.link] ?? '/home'; if (to === '/home') router.dismissTo(to); else router.push(to); };
  return (
    <Screen header={<Header onBack={goBack} end={<LinkBtn title={t('notices.settings')} onPress={() => router.push('/notices/settings')} />} />}>
      <HiddenBanner />
      <Title title={t('home.notices')} />
      <Load query={query}>{(list) => (list.length + news.length
        ? <Group style={{ marginTop: 16 }}>{list.map((n, i) => { const { title, note } = words(n); return <Row key={`${n.code}${i}`} title={title} note={note} onPress={() => open(n)} />; })}{news.map((x) => <DividendRow key={`${x.dividend.code}${x.dividend.exDay}`} news={x} />)}</Group>
        : <Txt style={{ marginTop: 14 }}>{t('notices.none')}</Txt>)}</Load>
    </Screen>
  );
}
