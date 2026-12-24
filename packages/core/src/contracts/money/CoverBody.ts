import type { CommitmentBody } from './CommitmentBody';

/** Money that is in hand now and is not income. */
export interface CoverBody {
  from: 'emergency' | 'savings' | 'reserve' | 'borrow';
  /** The savings account, or the commitment whose earlier months are used. */
  sourceId?: number;
  amount: number;
  /** borrow: how it is paid back. Without it, once next month. */
  debt?: CommitmentBody;
}
