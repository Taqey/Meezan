import { googleWebClientId } from '@/lib/features';

/** Opens the phone's account picker. Null when the person closes it. The library is loaded here because it breaks Expo Go. */
export async function pickGoogleAccount(): Promise<string | null> {
  const { GoogleSignin } = await import('@react-native-google-signin/google-signin');
  GoogleSignin.configure({ webClientId: googleWebClientId });
  await GoogleSignin.hasPlayServices({ showPlayServicesUpdateDialog: true });
  // Without this the last account is taken in silence, and nobody can choose another.
  await GoogleSignin.signOut();
  const answer = await GoogleSignin.signIn();
  return answer.type === 'success' ? answer.data.idToken : null;
}
