import React, { ReactNode, useEffect } from 'react';
import { useLocation } from 'react-router-dom';
import { FilterProvider } from '../components/Statistics/MaterialComponent/StatisticFilterContext.tsx';
import AuthChecker from '../pages/authentication/AuthChecker.tsx';
import PrivateRoute from './PrivateRoutes.tsx';
import AdminRoute from './AdminRoutes.tsx';

// Scroll to top when route changes
export const ScrollToTop: React.FC = () => {
  const { pathname } = useLocation();
  useEffect(() => {
    window.scrollTo({ top: 0, left: 0, behavior: 'smooth' });
  }, [pathname]);
  return null;
};

// Common wrapper with FilterProvider + ScrollToTop
export const PageWrapper = ({ children }: { children: ReactNode }) => (
  <FilterProvider>
    <ScrollToTop />
    {children}
  </FilterProvider>
);

// Wrappers for auth
export const withAuth = (element: ReactNode) => (
  <>
    <AuthChecker />
    <PrivateRoute />
    {element}
  </>
);

export const withAdminAuth = (element: ReactNode) => (
  <>
    <AuthChecker />
    {/* <PrivateRoute /> */}
    <AdminRoute />
    {element}
  </>
);

// Simple helper to apply PageWrapper
export const withPageWrapper = (element: ReactNode) => (
  <PageWrapper>{element}</PageWrapper>
);
