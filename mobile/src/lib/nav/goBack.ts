import { router } from 'expo-router';

/** Back, or home when the page was opened directly. */
export function goBack(): void {
  if (router.canGoBack()) router.back();
  else router.replace('/home');
}
