'use client';

import { useEffect, useState } from 'react';
import { useRouter, usePathname } from 'next/navigation';
import { useAuthStore } from '@/lib/store';
import { authApi } from '@/lib/api';
import { PageLoading } from './Loading';

const publicPaths = ['/login', '/landing'];

export default function AuthGuard({ children }: { children: React.ReactNode }) {
  const router = useRouter();
  const pathname = usePathname();
  const { token, logout } = useAuthStore();
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    const checkAuth = async () => {
      const isPublicPath = publicPaths.includes(pathname);

      // No token and not on a public page → redirect to login
      if (!token && !isPublicPath) {
        router.push('/login');
        setIsLoading(false);
        return;
      }

      // No token but on public path → just show the page
      if (!token) {
        setIsLoading(false);
        return;
      }

      // Skip verification for mock/demo tokens (no backend needed)
      if (token.startsWith('mock-worker-token-') || token.startsWith('demo-superadmin-token-')) {
        if (pathname === '/login') {
          router.push('/');
        }
        setIsLoading(false);
        return;
      }

      // Verify real tokens with the backend
      try {
        const response = await authApi.verify();
        if (response.valid) {
          if (pathname === '/login') {
            router.push('/');
          }
        } else {
          logout();
          if (!isPublicPath) {
            router.push('/login');
          }
        }
      } catch {
        // Backend is down — don't loop forever, just let the user stay on login
        logout();
        if (!isPublicPath) {
          router.push('/login');
        }
      } finally {
        setIsLoading(false);
      }
    };

    checkAuth();
  }, [token, pathname, router, logout]);

  if (isLoading) {
    return <PageLoading />;
  }

  return <>{children}</>;
}
