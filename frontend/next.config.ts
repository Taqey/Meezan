import type { NextConfig } from 'next';

const nextConfig: NextConfig = {
  transpilePackages: ['@meezan/core'],
  images: {
    unoptimized: true,
  },
};

export default nextConfig;
