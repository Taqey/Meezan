import Constants, { ExecutionEnvironment } from 'expo-constants';
import { Platform } from 'react-native';

/** The web client of the owner's Google project. It is public; the API accepts tokens made for this id only. */
export const googleWebClientId = process.env.EXPO_PUBLIC_GOOGLE_WEB_CLIENT_ID ?? '289061768707-b2ep1dp6o0r721c07128j158a7qnul5c.apps.googleusercontent.com';

/** Google needs its own native part, which a browser and Expo Go do not have, and a server, which the sample data does not. */
export const features: { readonly googleSignIn: boolean } = {
  googleSignIn: process.env.EXPO_PUBLIC_API !== 'mock' && Platform.OS === 'android' && Constants.executionEnvironment !== ExecutionEnvironment.StoreClient,
};
