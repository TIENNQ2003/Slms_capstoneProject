import { Outlet } from 'react-router-dom';
import { ScrollToTop } from './routes';
import AuthChecker from '../pages/authentication/AuthChecker';
import PrivateRoute from './PrivateRoutes';

const ProtectedLayout = () => {
  return (
    <>
      <ScrollToTop />
      <AuthChecker />
      <PrivateRoute />
      <Outlet />
    </>
  );
};

export default ProtectedLayout;
