import type { FundCategoryDto } from '@meezan/core/contracts/market/FundCategoryDto';
import { router, useLocalSearchParams } from 'expo-router';
import { View } from 'react-native';
import { Card } from '@/components/ui/Card';
import { Group } from '@/components/ui/Group';
import { Header } from '@/components/ui/Header';
import { IconTile } from '@/components/ui/icons/IconTile';
import { ListBones } from '@/components/ui/ListBones';
import { Load } from '@/components/ui/Load';
import { Row } from '@/components/ui/Row';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Txt } from '@/components/ui/Txt';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { indexNumber, isPassive } from '../hooks/byIndex';
import { fundIcon } from '../hooks/fundIcon';
import { useFundCategories } from '../hooks/useMarket';

/** One level of the fund tree. A type with both kinds asks "Shariah or conventional" last, except passive funds, which are divided by index. */
export function FundTreeScreen() {
  const { t } = useLocale();
  const { category } = useLocalSearchParams<{ category?: string }>();
  const query = useFundCategories();
  const here = query.data?.find((x) => x.slug === category);
  return (
    <Screen testID="fund-tree" header={<Header onBack={goBack} />}>
      <Title title={here?.name ?? t('markets.funds')} note={here ? here.note : t('fund.pick')} />
      <View style={{ marginTop: 16 }}><Load query={query} bones={<ListBones rows={6} />}>{(all) => <Level all={all} here={here} />}</Load></View>
    </Screen>
  );
}

function Level({ all, here }: { all: readonly FundCategoryDto[]; here?: FundCategoryDto }) {
  const { t } = useLocale();
  const children = all.filter((x) => x.parent === here?.slug);
  const list = (slug: string, shariah?: boolean) => router.push({ pathname: '/markets/funds/list', params: { category: slug, ...(shariah === undefined ? {} : { shariah: shariah ? '1' : '0' }) } });
  const open = (x: FundCategoryDto) => {
    const mixed = x.shariahCount > 0 && x.shariahCount < x.count && !isPassive(all, x.slug);
    if (all.some((y) => y.parent === x.slug) || mixed) router.push({ pathname: '/markets/funds', params: { category: x.slug } });
    else list(x.slug);
  };
  if (here && !children.length) {
    if (!here.count) return <Card style={{ marginTop: 0, padding: 20 }}><Txt size={19} weight="semibold">{t('fund.none')}</Txt></Card>;
    return (
      <Group>
        <Row tall testID="fund-shariah" icon={<IconTile kind="sh1" />} title={t('fund.shariah')} note={t('fund.shariahNote')} value={String(here.shariahCount)} onPress={() => list(here.slug, true)} />
        <Row tall testID="fund-conventional" icon={<IconTile kind="sh0" />} title={t('fund.conventional')} note={t('fund.conventionalNote')} value={String(here.count - here.shariahCount)} onPress={() => list(here.slug, false)} />
      </Group>
    );
  }
  const shown = [...children.filter((x) => x.count > 0), ...(here ? [] : children.filter((x) => !x.count))];
  return <Group>{shown.map((x) => <Row key={x.slug} tall testID={`category-${x.slug}`} disabled={!x.count} icon={indexNumber(x) ? <IconTile label={indexNumber(x)} /> : <IconTile kind={fundIcon(x.slug)} />} title={x.name} note={x.count ? x.note : t('fund.none')} value={x.count ? String(x.count) : t('fund.soon')} onPress={() => open(x)} />)}</Group>;
}
