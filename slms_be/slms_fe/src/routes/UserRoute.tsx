import React, { useEffect, useState } from 'react';
import { Navigate, Outlet, useLocation, useNavigate } from 'react-router-dom';
import axiosInstance from '../configs/AxiosConfig';
import { notification, Skeleton } from 'antd';
import { isTokenValid } from '../helper/Auth';
import { queryClient } from '../configs/queryClient';

const UserRoute: React.FC = () => {
  const location = useLocation();
  const [isLoading, setIsLoading] = useState(true);
  const [isUser, setIsUser] = useState(false);

  const navigate = useNavigate();

  useEffect(() => {
    const fetchProfile = async () => {
      setIsLoading(true);

      const token = localStorage.getItem('accessToken');
      if (!token) {
        setIsLoading(false);
        return;
      }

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
        const isUser = res.data.data.isAdmin == 0;

        setIsUser(isUser);
      } catch (err) {
        console.error('Lỗi xác thực User:', err);
        localStorage.removeItem('accessToken');
        queryClient.clear();

        notification.error({
          message: 'Không thể kết nối tới server',
          description: 'Vui lòng thử lại sau hoặc đăng nhập lại.',
        });

        setIsUser(false);
      } finally {
        // 🚀 sau khi xong API (thành công hoặc lỗi) → tắt loading
        setIsLoading(false);
      }
    };

    fetchProfile();
  }, []);

  if (isLoading) {
    // 👇 Hiển thị skeleton trong lúc loading
    return (
      <div style={{ padding: 24 }}>
        <Skeleton active paragraph={{ rows: 4 }} />
      </div>
    );
  }

  return isUser ? (
    <Outlet />
  ) : (
    <Navigate to="/auth/signin" replace state={{ from: location }} />
  );
};

export default UserRoute;
