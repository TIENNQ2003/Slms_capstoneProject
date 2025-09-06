import { createBrowserRouter, Navigate, useLocation } from 'react-router-dom';
import {
  AccountDeactivePage,
  BiddingDashboardPage,
  DefaultDashboardPage,
  ArticleNuance,
  ErrorPage,
  MarketingDashboardPage,
  PasswordResetPage,
  ProjectsDashboardPage,
  SignInPage,
  SignUpPage,
  SitemapPage,
  UserProfileDetailsPage,
  LearningDashboardPage,
  ChangePassword,
  HomePage,
} from '../pages';
import { DashboardLayout, GuestLayout, UserAccountLayout } from '../layouts';
import React, { ReactNode, useEffect } from 'react';
import { SocialObject } from '../pages/objects/SocialObject.tsx';
import { PostsPage } from '../pages/posts.tsx';
import { FilterProvider } from '../components/Statistics/MaterialComponent/StatisticFilterContext.tsx';
import AdminRoute from './AdminRoutes.tsx';
import Unauthorized from './Unauthorized.tsx';
import PdfReportConfigurator from '../pages/report/pdf/ExportPDFReport.tsx';
import ReportSettings from '../pages/report/email/SendEmailReport.tsx';
import SystemCostManagement from '../pages/admin/SystemCostManagement.tsx';
import PrivacyPolicyPage from '../pages/privacy/PrivacyPage.tsx';
import SupportPage from '../pages/support/SupportPage.tsx';
import UserManagement from '../pages/admin/UserManagement.tsx';
import RevenueManagement from '../pages/admin/RevenueManagement.tsx';
import SettingAdmin from '../pages/admin/SettingAdmin.tsx';
import UpgradePlanPage from '../pages/apipage/PricingPage.tsx';
import { CrawlerManagementPage } from '../pages/crawler/CrawlerDataManagement.tsx';
import ApiManagement from '../pages/admin/ApiManagement.tsx';
import ReportApiPage from '../pages/apipage/ReportApiPage.tsx';
import ApiDetailPage from '../pages/apipage/ApiDetailPage.tsx';
import NotificationsPage from '../pages/notifications';
import { ConsultationForm } from '../pages/homepage/Contact/ConsultationForm.tsx';
import { SuccessScreen } from '../pages/homepage/Contact/SendFormSuccess.tsx';
import ConsultationManagement from '../pages/admin/ConsultationManagement.tsx';
import ContactUs from '../pages/homepage/Contact/ContactPage.tsx';
import { SupportSuccessScreen } from '../pages/support/SupportSuccessPage.tsx';
import SupportManagement from '../pages/admin/SupportManagement.tsx';
import AdminDataStoragePanel from '../components/Admin/StorageManagement/AdminDataStorage.tsx';
import UserRoute from './UserRoute.tsx';
// Custom scroll restoration function

// Custom scroll restoration
export const ScrollToTop: React.FC = () => {
  const { pathname } = useLocation();

  useEffect(() => {
    window.scrollTo({
      top: 0,
      left: 0,
      behavior: 'smooth',
    });
  }, [pathname]);

  return null;
};

// Page wrapper with common providers
const PageWrapper = ({ children }: { children: ReactNode }) => (
  <FilterProvider>
    <ScrollToTop />
    {children}
  </FilterProvider>
);

// Auth wrapper for private routes

const guestRoutes = {
  element: <PageWrapper children={<GuestLayout />} />,
  errorElement: <ErrorPage />,
  children: [
    { path: '/', element: <Navigate to="/homepage" replace /> },
    { path: 'homepage', element: <HomePage /> },
    { path: 'auth/signin', element: <SignInPage /> },
    { path: 'auth/signup', element: <SignUpPage /> },
    { path: 'auth/password-reset', element: <PasswordResetPage /> },
    { path: 'auth/account-delete', element: <AccountDeactivePage /> },
    { path: 'contact-us', element: <ContactUs /> },
    { path: 'register-for-consultation', element: <ConsultationForm /> },
    { path: 'send-form-success', element: <SuccessScreen /> },
  ],
};

// User routes
const userRoutes = {
  element: <UserRoute />, // 👈 check authorized cho user
  children: [
    {
      path: '/dashboards',
      element: <PageWrapper children={<DashboardLayout />} />,
      children: [
        { path: 'default', element: <DefaultDashboardPage /> },
        { path: 'summary-report', element: <ProjectsDashboardPage /> },
        { path: 'article-nuance', element: <ArticleNuance /> },
        { path: 'rank', element: <MarketingDashboardPage /> },
        { path: 'analysis', element: <BiddingDashboardPage /> },
        { path: 'mention', element: <LearningDashboardPage /> },
      ],
    },
    {
      path: '/report',
      element: <PageWrapper children={<DashboardLayout />} />,
      children: [
        { path: 'send-email', element: <ReportSettings /> },
        { path: 'export-pdf', element: <PdfReportConfigurator /> },
      ],
    },
    {
      path: '/topics',
      element: <PageWrapper children={<DashboardLayout />} />,
      children: [{ index: true, element: <SitemapPage /> }],
    },
    {
      path: '/posts',
      element: <PageWrapper children={<DashboardLayout />} />,
      children: [{ index: true, element: <PostsPage /> }],
    },
    {
      path: '/user-profile',
      element: <PageWrapper children={<UserAccountLayout />} />,
      children: [
        { path: 'details', element: <UserProfileDetailsPage /> },
        { path: 'preferences', element: <ChangePassword /> },
      ],
    },
    {
      path: '/privacy',
      element: <PageWrapper children={<DashboardLayout />} />,
      children: [{ index: true, element: <PrivacyPolicyPage /> }],
    },
    {
      path: '/support',
      element: <PageWrapper children={<DashboardLayout />} />,
      children: [{ index: true, element: <SupportPage /> }],
    },
    {
      path: '/success-support',
      element: <PageWrapper children={<DashboardLayout />} />,
      children: [{ index: true, element: <SupportSuccessScreen /> }],
    },
    {
      path: '/notifications',
      element: <PageWrapper children={<DashboardLayout />} />,
      children: [{ index: true, element: <NotificationsPage /> }],
    },
    {
      path: '/crawl-data',
      element: <PageWrapper children={<DashboardLayout />} />,
      children: [{ index: true, element: <CrawlerManagementPage /> }],
    },
    {
      path: '/object-collect',
      element: <PageWrapper children={<DashboardLayout />} />,
      children: [{ index: true, element: <SocialObject /> }],
    },
    {
      path: '/pricing',
      element: <PageWrapper children={<DashboardLayout />} />,
      children: [{ index: true, element: <UpgradePlanPage /> }],
    },
  ],
};

// Admin routes giữ nguyên
const adminRoutes = {
  element: <AdminRoute />,
  children: [
    {
      path: '/admin',
      element: <PageWrapper children={<DashboardLayout />} />,
      children: [
        { path: 'revenue', element: <RevenueManagement /> },
        { path: 'systemCost', element: <SystemCostManagement /> },
        { path: 'users-management', element: <UserManagement /> },
        { path: 'pricing', element: <UpgradePlanPage /> },
        { path: 'report-api', element: <ReportApiPage /> },
        { path: 'report-api/detail/:id', element: <ApiDetailPage /> },
        { path: 'consultations', element: <ConsultationManagement /> },
        { path: 'technical-support', element: <SupportManagement /> },
        { path: 'storage-management', element: <AdminDataStoragePanel /> },
        { path: 'admin-profile', element: <UserProfileDetailsPage /> },
        { path: 'setting', element: <SettingAdmin /> },
      ],
    },
  ],
};

const router = createBrowserRouter([
  guestRoutes,
  userRoutes,
  adminRoutes,
  { path: '/unauthorized', element: <Unauthorized /> },
  // { path: '*', element: <ErrorPage /> },
  { path: '*', element: <Navigate to="/unauthorized" replace /> },
]);

export default router;
