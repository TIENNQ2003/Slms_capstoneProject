import React from 'react';

import { DashboardLayout } from '../layouts';

import RevenueManagement from '../pages/admin/RevenueManagement';
import SystemCostManagement from '../pages/admin/SystemCostManagement';
import UserManagement from '../pages/admin/UserManagement';
import UpgradePlanPage from '../pages/apipage/PricingPage';
import ReportApiPage from '../pages/apipage/ReportApiPage';
import ApiDetailPage from '../pages/apipage/ApiDetailPage';
import ConsultationManagement from '../pages/admin/ConsultationManagement';
import SupportManagement from '../pages/admin/SupportManagement';
import AdminDataStoragePanel from '../components/Admin/StorageManagement/AdminDataStorage';
import { UserProfileDetailsPage } from '../pages';
import SettingAdmin from '../pages/admin/SettingAdmin';
import ApiManagement from '../pages/admin/ApiManagement';
import { withAdminAuth, withPageWrapper } from './routesWrapper';

export const adminRoutes = [
  {
    path: '/admin',
    element: withAdminAuth(withPageWrapper(<DashboardLayout />)),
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
      { path: 'api-management', element: <ApiManagement /> },
    ],
  },
];
