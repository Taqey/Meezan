import type { Metadata } from 'next';
import { AppSettingsProvider } from '@/lib/AppSettingsProvider';
import './globals.css';

export const metadata: Metadata = {
  title: 'Meezan | ميزان',
  description: 'Personal Economic OS for Egypt',
};

export default function RootLayout({ children }: { children: React.ReactNode }) {
  return (
    <html lang="ar" dir="rtl" data-theme="dark">
      <body>
        <AppSettingsProvider>{children}</AppSettingsProvider>
      </body>
    </html>
  );
}
