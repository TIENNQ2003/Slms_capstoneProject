import React from 'react';
import { Navigate } from 'react-router-dom';
import {
  AccountDeactivePage,
  ErrorPage,
  HomePage,
  PasswordResetPage,
  SignInPage,
  SignUpPage,
} from '../pages';
import { GuestLayout, DashboardLayout } from '../layouts';

import { ConsultationForm } from '../pages/homepage/Contact/ConsultationForm.tsx';
import { SuccessScreen } from '../pages/homepage/Contact/SendFormSuccess.tsx';
import PrivacyPolicyPage from '../pages/privacy/PrivacyPage.tsx';
import SupportPage from '../pages/support/SupportPage.tsx';
import { SupportSuccessScreen } from '../pages/support/SupportSuccessPage.tsx';
import { withPageWrapper } from './routesWrapper.tsx';
import ContactUs from '../pages/homepage/Contact/ContactPage.tsx';
import CustomPage from '../pages/CustomPage.tsx';

export const publicRoutes = [
  {
    path: '/',
    element: withPageWrapper(<GuestLayout />),
    errorElement: <ErrorPage />,
    children: [
      { index: true, element: <Navigate to="/homepage" replace /> },
      { path: 'auth/signin', element: <SignInPage /> },
    ],
  },
  {
    path: '/homepage',
    element: withPageWrapper(<GuestLayout />),
    errorElement: <ErrorPage />,
    children: [{ index: true, element: <HomePage /> }],
  },
  {
    path: '/register-for-consultation',
    element: withPageWrapper(<GuestLayout />),
    errorElement: <ErrorPage />,
    children: [{ index: true, element: <ConsultationForm /> }],
  },
  {
    path: '/contact-us',
    element: withPageWrapper(<GuestLayout />),
    errorElement: <ErrorPage />,
    children: [{ index: true, element: <ContactUs /> }],
  },
  {
    path: '/send-form-success',
    element: withPageWrapper(<GuestLayout />),
    errorElement: <ErrorPage />,
    children: [{ index: true, element: <SuccessScreen /> }],
  },
  {
    path: '/auth',
    errorElement: <ErrorPage />,
    children: [
      { path: 'signup', element: <SignUpPage /> },
      { path: 'signin', element: <SignInPage /> },
      { path: 'password-reset', element: <PasswordResetPage /> },
      { path: 'account-delete', element: <AccountDeactivePage /> },
    ],
  },
  {
    path: '/privacy',
    element: withPageWrapper(<DashboardLayout />),
    errorElement: <ErrorPage />,
    children: [{ index: true, element: <PrivacyPolicyPage /> }],
  },
  {
    path: '/support',
    element: withPageWrapper(<DashboardLayout />),
    errorElement: <ErrorPage />,
    children: [{ index: true, element: <SupportPage /> }],
  },
  {
    path: '/success-support',
    element: withPageWrapper(<DashboardLayout />),
    errorElement: <ErrorPage />,
    children: [{ index: true, element: <SupportSuccessScreen /> }],
  },
  {
    path: '/custom',
    element: withPageWrapper(<DashboardLayout />),
    errorElement: <ErrorPage />,
    children: [{ index: true, element: <CustomPage /> }],
  },
];
