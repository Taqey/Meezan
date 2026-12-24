import type { ExpenseBody } from '@meezan/core/contracts/money/ExpenseBody';
import * as SQLite from 'expo-sqlite';

let opened: SQLite.SQLiteDatabase | null = null;

const db = () => {
  if (!opened) {
    opened = SQLite.openDatabaseSync('meezan.db');
    opened.execSync('PRAGMA journal_mode = WAL; DROP TABLE IF EXISTS expense_outbox; CREATE TABLE IF NOT EXISTS user_expense_outbox (client_id TEXT PRIMARY KEY NOT NULL, user_id TEXT NOT NULL, amount REAL NOT NULL, category_id INTEGER NOT NULL, on_day TEXT NOT NULL, note TEXT, created_at INTEGER NOT NULL);');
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

/** Expenses written on the phone and not yet confirmed by the server. Every row belongs to one user. */
export const outboxStorage = {
  list: (userId: string): ExpenseBody[] => db().getAllSync<Row>('SELECT * FROM user_expense_outbox WHERE user_id = ? ORDER BY created_at', userId).map((r) => ({ clientId: r.client_id, amount: r.amount, categoryId: r.category_id, on: r.on_day, note: r.note ?? undefined })),
  put: (userId: string, x: ExpenseBody): void => { db().runSync('INSERT OR REPLACE INTO user_expense_outbox VALUES (?, ?, ?, ?, ?, ?, ?)', x.clientId, userId, x.amount, x.categoryId, x.on, x.note ?? null, Date.now()); },
  remove: (clientId: string): void => { db().runSync('DELETE FROM user_expense_outbox WHERE client_id = ?', clientId); },
  clear: (userId: string): void => { db().runSync('DELETE FROM user_expense_outbox WHERE user_id = ?', userId); },
};
