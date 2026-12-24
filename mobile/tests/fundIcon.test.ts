import { indexNumber } from '@/features/markets/hooks/byIndex';
import { fundIcon } from '@/features/markets/hooks/fundIcon';
import { fundTree } from '@/lib/mock/data/fundTree';
import raw from '../../backend/tools/Meezan.Seed/Data/reference.json';

interface Node { slug: string; en: string; children?: Node[] }

const reference = raw as unknown as { fundCategories: Node[] };
const flat = (nodes: readonly Node[], parent?: string): { slug: string; name: string; parent?: string }[] => nodes.flatMap((n) => [{ slug: n.slug, name: n.en, parent }, ...flat(n.children ?? [], n.slug)]);
const bare = (nodes: readonly { slug: string; name: string; parent?: string }[]) => nodes.filter((x) => !indexNumber({ ...x, count: 1, shariahCount: 0 }) && fundIcon(x.slug) === 'funds').map((x) => x.slug);

it('gives every category of the server its own icon, or the number of its index', () => {
  const server = flat(reference.fundCategories);
  expect(server.length).toBeGreaterThan(25);
  expect(bare(server)).toEqual([]);
});

it('gives every category of the mock one too', () => {
  expect(bare(fundTree.map((x) => ({ slug: x.slug, name: x.name.en, parent: x.parent })))).toEqual([]);
});
