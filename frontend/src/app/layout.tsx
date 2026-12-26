import type { Metadata, Viewport } from 'next';
import { Alexandria, IBM_Plex_Sans_Arabic } from 'next/font/google';
import { AppSettingsProvider } from '@/lib/AppSettingsProvider';
import './globals.css';

const alexandria = Alexandria({
  subsets: ['arabic', 'latin'],
  weight: ['600'],
  variable: '--font-alexandria',
  display: 'swap',
});

const ibmPlexSansArabic = IBM_Plex_Sans_Arabic({
  subsets: ['arabic', 'latin'],
  weight: ['400', '500', '600'],
  variable: '--font-ibm-plex-arabic',
  display: 'swap',
});

export const metadata: Metadata = {
  title: 'ميزان: المرتب راح فين؟',
  description:
    'المرتب نزل. راح فين؟ ميزان بينظم مصاريفك، ويعملك خطة، ويحسبلك أي قرار بفلوسك قبل ما تاخده.',
  openGraph: {
    title: 'ميزان: المرتب راح فين؟',
    description: 'نفس المرتب. شهر تاني. نظّم مصاريفك واستثمر بخطة.',
    type: 'website',
    locale: 'ar_EG',
  },
};

export const viewport: Viewport = {
  themeColor: '#10B981',
};

export default function RootLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  return (
    <html
      lang="ar"
      dir="rtl"
      className={`${alexandria.variable} ${ibmPlexSansArabic.variable}`}
    >
      <body>
        <AppSettingsProvider>{children}</AppSettingsProvider>
      </body>
    </html>
  );
}
