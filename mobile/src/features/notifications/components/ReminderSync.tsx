import { useReminders } from '../hooks/useReminders';

/** Draws nothing; it only keeps reminders up to date while the app is open. */
export function ReminderSync() {
  useReminders();
  return null;
}
