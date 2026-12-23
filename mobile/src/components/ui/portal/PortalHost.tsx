import { Fragment } from 'react';
import { usePortals } from './portalStore';

export function PortalHost() {
  const layers = usePortals((s) => s.layers);
  return layers.map(({ id, node }) => <Fragment key={id}>{node}</Fragment>);
}
