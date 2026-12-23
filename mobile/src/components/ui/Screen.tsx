import { Children } from 'react';
import type { ReactNode, Ref } from 'react';
import { KeyboardAvoidingView, Platform, ScrollView, View } from 'react-native';
import type { ScrollViewInstance } from 'react-native';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import { useTheme } from '@/providers/useTheme';
import { Enter } from './Enter';
import { FadeEdge } from './FadeEdge';

interface ScreenProps {
  header?: ReactNode;
  /** Stays on the screen while the content scrolls. */
  footer?: ReactNode;
  children?: ReactNode;
  gutter?: number;
  way?: 1 | -1;
  /** The last child takes the space that is left. */
  stretch?: boolean;
  ref?: Ref<ScrollViewInstance>;
  testID?: string;
}

/** A pushed screen: header on top, scrolling content, and the main action always within reach. */
export function Screen({ header, footer, children, gutter = 24, way, stretch, ref, testID }: ScreenProps) {
  const { c } = useTheme();
  const edge = useSafeAreaInsets();
  const items = Children.toArray(children);
  return (
    <KeyboardAvoidingView testID={testID} behavior={Platform.OS === 'ios' ? 'padding' : undefined} style={{ flex: 1, backgroundColor: c.bg, paddingTop: edge.top }}>
      <View style={{ paddingHorizontal: gutter }}>{header}</View>
      <ScrollView ref={ref} style={{ flex: 1 }} contentContainerStyle={{ flexGrow: 1, paddingHorizontal: gutter, paddingBottom: footer ? 20 : 28 + edge.bottom }} showsVerticalScrollIndicator={false} keyboardShouldPersistTaps="handled">
        {items.map((child, i) => <Enter key={i} at={i} way={way} style={stretch && i === items.length - 1 ? { flexGrow: 1 } : undefined}>{child}</Enter>)}
      </ScrollView>
      {footer ? (
        <View style={{ paddingHorizontal: gutter, paddingTop: 8, paddingBottom: Math.max(edge.bottom, 18), gap: 6, alignItems: 'center' }}>
          <FadeEdge color={c.bg} />
          {footer}
        </View>
      ) : null}
    </KeyboardAvoidingView>
  );
}
