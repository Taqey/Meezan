import type { ExpenseBody } from '@meezan/core/contracts/money/ExpenseBody';
import * as SQLite from 'expo-sqlite';

let opened: SQLite.SQLiteDatabase | null = null;

const db = () => {
  if (!opened) {
    opened = SQLite.openDatabaseSync('meezan.db');
    opened.execSync('PRAGMA journal_mode = WAL; CREATE TABLE IF NOT EXISTS expense_outbox (client_id TEXT PRIMARY KEY NOT NULL, amount REAL NOT NULL, category_id INTEGER NOT NULL, on_day TEXT NOT NULL, note TEXT, created_at INTEGER NOT NULL);');
  }
  return opened;
};

interface Row {
  client_id: string;
  amount: number;
  category_id: number;
  on_day: string;
  note: string | null;
}

/** Expenses written on the phone and not yet confirmed by the server. */
export const outboxStorage = {
  list: (): ExpenseBody[] => db().getAllSync<Row>('SELECT * FROM expense_outbox ORDER BY created_at').map((r) => ({ clientId: r.client_id, amount: r.amount, categoryId: r.category_id, on: r.on_day, note: r.note ?? undefined })),
  put: (x: ExpenseBody): void => { db().runSync('INSERT OR REPLACE INTO expense_outbox VALUES (?, ?, ?, ?, ?, ?)', x.clientId, x.amount, x.categoryId, x.on, x.note ?? null, Date.now()); },
  remove: (clientId: string): void => { db().runSync('DELETE FROM expense_outbox WHERE client_id = ?', clientId); },
  clear: (): void => { db().runSync('DELETE FROM expense_outbox'); },
};
