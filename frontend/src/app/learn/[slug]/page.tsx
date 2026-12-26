import type { Metadata } from 'next';
import { LessonReaderView } from '@/features/learn/components/LessonReaderView';
import { ACADEMY_LESSONS, findLessonBySlug } from '@/features/learn/data/lessonsData';

interface LessonPageProps {
  params: Promise<{ slug: string }>;
}

export function generateStaticParams() {
  return ACADEMY_LESSONS.map((lesson) => ({ slug: lesson.slug }));
}

export async function generateMetadata({ params }: LessonPageProps): Promise<Metadata> {
  const { slug } = await params;
  const lesson = findLessonBySlug(decodeURIComponent(slug));
  if (!lesson) {
    return {
      title: 'درس غير موجود — أكاديمية ميزان',
    };
  }
  return {
    title: `${lesson.title} — أكاديمية ميزان`,
    description: lesson.summary,
  };
}

export default async function LessonPage({ params }: LessonPageProps) {
  const { slug } = await params;
  return <LessonReaderView slug={decodeURIComponent(slug)} />;
}
