import { router } from 'expo-router';
import { useCallback } from 'react';
import { View } from 'react-native';
import { Gesture, GestureDetector } from 'react-native-gesture-handler';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import { Btn } from '@/components/ui/Btn';
import { Enter } from '@/components/ui/Enter';
import { Icon } from '@/components/ui/icons/Icon';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Tap } from '@/components/ui/Tap';
import { Title } from '@/components/ui/Title';
import type { TextKey } from '@/lib/i18n/types';
import { usePreferences } from '@/lib/preferences/preferencesStore';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { introImages } from '../components/introImages';
import { PhoneFrame } from '../components/PhoneFrame';
import { StoryBar } from '../components/StoryBar';
import { useStory } from '../hooks/useStory';

const SLIDES = [1, 2, 3] as const;
const EACH = 4500;

export function IntroScreen() {
  const { c, dark } = useTheme();
  const { t, lang, rtl } = useLocale();
  const edge = useSafeAreaInsets();
  const update = usePreferences((s) => s.update);
  const story = useStory(SLIDES.length);
  const { next } = story;
  const end = useCallback(() => next(), [next]);
  const slide = SLIDES[story.at] ?? 1;
  const image = introImages[lang][dark ? 'dark' : 'light'][story.at];
  const swipe = Gesture.Pan().runOnJS(true).activeOffsetX([-12, 12])
    .onBegin(story.hold).onFinalize(story.release)
    .onEnd((e) => { if (Math.abs(e.translationX) > 40) story.move(e.translationX > 0 === rtl ? 1 : -1); });
  return (
    <View testID="intro" style={{ flex: 1, backgroundColor: c.bg, paddingTop: edge.top, paddingBottom: Math.max(edge.bottom, 18), paddingHorizontal: 24 }}>
      <View style={{ flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', minHeight: 52 }}>
        <View style={{ flexDirection: 'row', alignItems: 'center', marginStart: -12 }}>
          <Tap onPress={story.toggle} label={t(story.paused ? 'intro.play' : 'intro.pause')} style={{ width: 44, height: 44, borderRadius: 22, alignItems: 'center', justifyContent: 'center' }}><Icon name={story.paused ? 'play' : 'pause'} size={20} /></Tap>
          {SLIDES.map((n, i) => <StoryBar key={n} on={i === story.at} running={story.running} duration={EACH} onEnd={end} onPress={() => story.go(i)} label={t(`intro.${n}.title` as TextKey)} />)}
        </View>
        <LinkBtn testID="language" title={t('intro.language')} onPress={() => update({ lang: lang === 'ar' ? 'en' : 'ar' })} />
      </View>
      <GestureDetector gesture={swipe}>
        <View style={{ flex: 1 }}>
          <Enter key={`${lang}${slide}`} way={story.way} distance={60} style={{ flex: 1 }}>
            <Title center title={t(`intro.${slide}.title`)} note={t(`intro.${slide}.note`)} />
            {image ? <PhoneFrame source={image} /> : null}
          </Enter>
        </View>
      </GestureDetector>
      <View style={{ gap: 6, alignItems: 'center', paddingTop: 8 }}>
        <Btn testID="start" title={t('intro.start')} onPress={() => router.push('/name')} />
        <LinkBtn testID="login" title={t('intro.haveAccount')} onPress={() => router.push('/login')} />
      </View>
    </View>
  );
}
