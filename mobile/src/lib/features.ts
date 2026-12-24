import Constants, { ExecutionEnvironment } from 'expo-constants';
import { Platform } from 'react-native';

/** Public, like every EXPO_PUBLIC_ value. The API accepts tokens made for this id only. */
export const googleWebClientId = process.env.EXPO_PUBLIC_GOOGLE_WEB_CLIENT_ID ?? '';

/** Google needs its own native part, which a browser and Expo Go do not have. */
export const features: { readonly googleSignIn: boolean } = {
  googleSignIn: googleWebClientId !== '' && Platform.OS === 'android' && Constants.executionEnvironment !== ExecutionEnvironment.StoreClient,
};
