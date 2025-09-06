import React, { useMemo } from 'react';
import { Navigate, Outlet, useLocation } from 'react-router-dom';
import { jwtDecode } from 'jwt-decode';

interface PrivateRouteProps {
  allowedRoles?: string[];
  children?: React.ReactNode;
}

const PrivateRoute: React.FC<PrivateRouteProps> = ({
  allowedRoles,
  children,
}) => {
  const location = useLocation();

  const { isAuth, role } = useMemo(() => {
    const token = localStorage.getItem('accessToken');
    if (!token) return { isAuth: false, role: null };

    try {
      const decoded: any = jwtDecode(token);
      const userRole =
        decoded['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];

      return { isAuth: true, role: userRole };
    } catch {
      return { isAuth: false, role: null };
    }
  }, []);

  if (!isAuth) {
    return <Navigate to="/auth/signin" replace state={{ from: location }} />;
  }

  if (allowedRoles && !allowedRoles.includes(role)) {
    return <Navigate to="/unauthorized" replace />;
  }

  return <>{children || <Outlet />}</>;
};

export default PrivateRoute;
