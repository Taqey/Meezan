export type TourSpotName = 'inHand' | 'record' | 'tasks' | 'health' | 'spending' | 'tools' | 'markets' | 'account';

/** What the tour shows, in order: the section it opens and the place it lights up. A place that is not on the page is passed over. */
export const TOUR: readonly { spot: TourSpotName; tab: '/home' | '/assistant' | '/expenses' | '/decisions' | '/markets' }[] = [
  { spot: 'inHand', tab: '/home' }, { spot: 'record', tab: '/home' }, { spot: 'tasks', tab: '/home' },
  { spot: 'health', tab: '/assistant' }, { spot: 'spending', tab: '/expenses' }, { spot: 'tools', tab: '/decisions' }, { spot: 'markets', tab: '/markets' },
  { spot: 'account', tab: '/home' },
];
