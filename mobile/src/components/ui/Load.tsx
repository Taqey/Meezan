import type { UseQueryResult } from '@tanstack/react-query';
import type { ReactNode } from 'react';
import { ListBones } from './ListBones';
import { Trouble } from './Trouble';

interface LoadProps<T> {
  query: UseQueryResult<T>;
  /** The loading shape; the default is a list. */
  bones?: ReactNode;
  children(data: T): ReactNode;
}

/** Loading, error with retry, or the content. Data already on the phone stays visible when a refresh fails. */
export function Load<T>({ query, bones, children }: LoadProps<T>) {
  if (query.data !== undefined) return children(query.data);
  if (query.isError) return <Trouble error={query.error} retry={() => void query.refetch()} />;
  return bones ?? <ListBones />;
}
