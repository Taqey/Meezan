import * as Notifications from 'expo-notifications';
import { dayParts } from '@/lib/dates/dayParts';
import type { Reminder } from './reminders';

const HOUR = 10;

/** Replaces every reminder on this phone with the given ones. */
export async function schedule(list: readonly (Reminder & { title: string; body: string })[]): Promise<void> {
  const { granted } = await Notifications.getPermissionsAsync();
  if (!granted) return;
  await Notifications.cancelAllScheduledNotificationsAsync();
  for (const { id, on, title, body } of list) {
    const { year, month, day } = dayParts(on);
    await Notifications.scheduleNotificationAsync({ identifier: id, content: { title, body }, trigger: { type: Notifications.SchedulableTriggerInputTypes.DATE, date: new Date(year, month, day, HOUR) } });
  }
}

/** Asked only when the user turns a kind on, never when the app opens. */
export async function askPermission(): Promise<boolean> {
  const now = await Notifications.getPermissionsAsync();
  return now.granted || (await Notifications.requestPermissionsAsync()).granted;
}
