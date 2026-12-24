import { act, render } from '@testing-library/react-native';
import { memo } from 'react';
import { HoldTheme } from '@/providers/HoldTheme';
import { ThemeContext } from '@/providers/ThemeProvider';
import { useTheme } from '@/providers/useTheme';
import { palette } from '@/lib/theme/palette';

let mockSeen = true;
jest.mock('expo-router', () => ({ useIsFocused: () => mockSeen }));

const light = { c: palette.light, dark: false };
const dark = { c: palette.dark, dark: true };
const drawn: boolean[] = [];
const Page = memo(function Page() { drawn.push(useTheme().dark); return null; });
const app = (theme: typeof light) => <ThemeContext value={theme}><HoldTheme><Page /></HoldTheme></ThemeContext>;

it('draws a covered page again only when it is seen', async () => {
  const view = await render(app(light));
  mockSeen = false;
  await act(async () => { await view.rerender(app(dark)); });
  expect(drawn).toEqual([false]);
  mockSeen = true;
  await act(async () => { await view.rerender(app(dark)); });
  expect(drawn).toEqual([false, true]);
});
