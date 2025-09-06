import React, { useEffect, useState } from 'react';
import { Button, Skeleton } from 'antd';
import { useNavigate } from 'react-router-dom';
import { jwtDecode } from 'jwt-decode';
import './HomePage.css';
import { useQueryClient } from '@tanstack/react-query';
import axiosInstance from '../../configs/AxiosConfig';

interface JwtPayload {
  exp: number;
  [key: string]: any;
}

export const HeaderBar = () => {
  const navigate = useNavigate();
  const queryClient = useQueryClient();

  const [isLoggedIn, setIsLoggedIn] = useState(false);
  const [loading, setLoading] = useState(true);
  const [isAdmin, setIsAdmin] = useState<number | null>(null); // 👈 0 | 1 | null

  const checkToken = () => {
    const token = localStorage.getItem('accessToken');
    if (!token) return false;
    try {
      const decoded: JwtPayload = jwtDecode(token);
      const isExpired = decoded.exp * 1000 < Date.now();
      return !isExpired;
    } catch {
      return false;
    }
  };

  useEffect(() => {
    const init = async () => {
      const loggedIn = checkToken();

      setIsLoggedIn(loggedIn);

      if (loggedIn) {
        try {
          const res = await axiosInstance.get('/auth/profile');

          setIsAdmin(res.data.data.isAdmin); // 👈 0 hoặc 1
        } catch (err) {
          console.error('Fetch profile failed', err);
          setIsAdmin(null);
        }
      }

      setLoading(false);
    };

    init();

    const syncLoginState = () => {
      setIsLoggedIn(checkToken());
    };
    window.addEventListener('storage', syncLoginState);
    return () => {
      window.removeEventListener('storage', syncLoginState);
    };
  }, []);

  const handleLogout = () => {
    queryClient.clear();
    localStorage.removeItem('accessToken');
    setIsLoggedIn(false);
    setIsAdmin(null);
    window.dispatchEvent(new Event('storage'));
  };

  const handleGoDashboard = () => {
    if (isAdmin === null) {
      // fallback nếu chưa fetch được profile
      navigate('/homepage');
      return;
    }

    if (isAdmin == 1) {
      navigate('/admin/users-management');
    } else {
      navigate('/dashboards/default');
    }
  };

  return (
    <header className="homepage-header">
      <div
        className="logo"
        onClick={() => navigate('/homepage')}
        style={{ cursor: 'pointer' }}
      >
        SLMS - Hệ thống thu thập tin tức
      </div>

      <div className="actions">
        {loading ? (
          <Skeleton.Button active size="default" style={{ width: 120 }} />
        ) : isLoggedIn ? (
          <>
            {isAdmin !== null && (
              <Button type="primary" onClick={handleGoDashboard}>
                Bảng điều khiển
              </Button>
            )}
            <Button type="primary" danger onClick={handleLogout}>
              Đăng xuất
            </Button>
          </>
        ) : (
          <Button type="default" onClick={() => navigate('/auth/signin')}>
            Đăng nhập
          </Button>
        )}
      </div>
    </header>
  );
};
