import type { Metadata } from 'next';
import { Suspense } from 'react';
import { Cairo } from 'next/font/google';
import './globals.css';
import { AuthProvider } from '@/context/AuthContext';
import { AppShell } from '@/components/AppShell';

const cairo = Cairo({
  subsets: ['arabic', 'latin'],
  variable: '--font-arabic',
  display: 'swap',
});

export const metadata: Metadata = {
  title: 'ميزان | المساعد الاقتصادي الشخصي للسوق المصري',
  description:
    'خطط لميزانيتك وطوارئك، قارن الكاش بالتقسيط والعقار، وتعلّم البورصة واختر أفضل الصناديق الشرعية في مصر.',
};

export default function RootLayout({ children }: { children: React.ReactNode }) {
  return (
    <html lang="ar" dir="rtl" className={cairo.variable} suppressHydrationWarning>
      <body>
        <AuthProvider>
          <Suspense fallback={null}>
            <AppShell>{children}</AppShell>
          </Suspense>
        </AuthProvider>
      </body>
    </html>
  );
}
