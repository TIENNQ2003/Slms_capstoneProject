import React, { useEffect, useState } from 'react';
import { Navigate, Outlet, useLocation, useNavigate } from 'react-router-dom';
import axiosInstance from '../configs/AxiosConfig';
import { isTokenValid } from '../helper/Auth';
import { notification } from 'antd';
import { queryClient } from '../configs/queryClient';

const AdminRoute: React.FC = () => {
  const location = useLocation();

  const [isLoading, setIsLoading] = useState(true);

  const [isAdmin, setIsAdmin] = useState(false);

  const navigate = useNavigate();

  useEffect(() => {
    const fetchProfile = async () => {
      const token = localStorage.getItem('accessToken');

      if (!token) return setIsLoading(false);

      if (!isTokenValid(token)) {
        notification.warning({
          message: 'Phiên đăng nhập đã hết hạn',
          description: 'Phiên đăng nhập đã hết hạn, vui lòng đăng nhập lại.',
        });
        localStorage.removeItem('accessToken');
        queryClient.clear();

        navigate('/auth/signin', { replace: true });

        return;
      }

      try {
        const res = await axiosInstance.get('/auth/profile');

        const isAdmin = res.data.data.isAdmin == 1 ? true : false;

        setIsAdmin(isAdmin);
      } catch (err) {
        console.error('Lỗi xác thực Admin:', err);
        localStorage.removeItem('accessToken');
        queryClient.clear();

        notification.error({
          message: 'Không thể kết nối tới server',
          description: 'Vui lòng thử lại sau hoặc đăng nhập lại.',
        });

        setIsAdmin(false);
      } finally {
        setIsLoading(false);
      }
    };

    fetchProfile();
  }, []);

  if (isLoading) return null; // hoặc loading spinner

  return isAdmin ? (
    <Outlet />
  ) : (
    <Navigate to="/auth/signin" replace state={{ from: location }} />
  );
};

export default AdminRoute;
