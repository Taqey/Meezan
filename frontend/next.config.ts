import type { NextConfig } from 'next';

const API_ORIGIN = (process.env.NEXT_PUBLIC_API_URL || 'https://meezaan.runasp.net').replace(/\/+$/, '');

const nextConfig: NextConfig = {
  transpilePackages: ['@meezan/core'],
  images: {
    unoptimized: true,
  },
  async rewrites() {
    return [
      {
        source: '/api/v1/:path*',
        destination: `${API_ORIGIN}/api/v1/:path*`,
      },
    ];
  },
};

export default nextConfig;
