import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { render, screen } from '@testing-library/react-native';
import type { ReactElement } from 'react';
import { SafeAreaProvider } from 'react-native-safe-area-context';
import { LoginScreen } from '@/features/auth/screens/LoginScreen';
import { RegisterScreen } from '@/features/auth/screens/RegisterScreen';

jest.mock('expo-router', () => ({ router: {}, useRouter: () => ({}), useIsFocused: () => true }));

const page = (screenOf: ReactElement) => (
  <SafeAreaProvider initialMetrics={{ frame: { x: 0, y: 0, width: 390, height: 844 }, insets: { top: 0, bottom: 0, left: 0, right: 0 } }}>
    <QueryClientProvider client={new QueryClient()}>{screenOf}</QueryClientProvider>
  </SafeAreaProvider>
);

it.each([['login', <LoginScreen key="l" />], ['register', <RegisterScreen key="r" />]])('offers no Google button on %s while the API has none', async (_, screenOf) => {
  await render(page(screenOf));
  expect(screen.getByTestId('email')).toBeTruthy();
  expect(screen.queryByText(/Google/)).toBeNull();
});
