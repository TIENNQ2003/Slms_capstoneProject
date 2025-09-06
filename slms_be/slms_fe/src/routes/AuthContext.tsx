import React, { createContext, useContext, useEffect, useState } from 'react';
import axiosInstance from '../configs/AxiosConfig';

// Kiểu dữ liệu user
interface User {
  id: number;
  email: string;
  isAdmin: number;
}

interface AuthContextType {
  user: User | null;
  loading: boolean;
  signOut: () => void;
}

const AuthContext = createContext<AuthContextType>({
  user: null,
  loading: true,
  signOut: () => {},
});

export const AuthProvider: React.FC<{ children: React.ReactNode }> = ({
  children,
}) => {
  const [user, setUser] = useState<User | null>(null);
  const [loading, setLoading] = useState(true);

  // 🚀 Gọi API lấy profile khi mount
  useEffect(() => {
    const fetchProfile = async () => {
      const token = localStorage.getItem('accessToken');
      if (!token) {
        setLoading(false);
        return;
      }

      try {
        const res = await axiosInstance.get('/auth/profile');
        setUser(res.data.data);
      } catch (err) {
        console.error('❌ Lỗi xác thực User:', err);
        localStorage.removeItem('accessToken');
        setUser(null);
      } finally {
        setLoading(false);
      }
    };

    fetchProfile();
  }, []);

  useEffect(() => {
    const handleStorageChange = (event: StorageEvent) => {
      if (event.key === 'accessToken' && !event.newValue) {
        // Token đã bị xóa ở tab khác
        setUser(null);
        window.location.href = '/auth/signin';
      }
    };

    window.addEventListener('storage', handleStorageChange);

    return () => {
      window.removeEventListener('storage', handleStorageChange);
    };
  }, []);

  // 🚀 Global axios interceptor để xử lý 401
  useEffect(() => {
    const interceptor = axiosInstance.interceptors.response.use(
      (response) => response,
      (error) => {
        if (error.response?.status === 401) {
          localStorage.removeItem('accessToken');
          setUser(null);
          window.location.href = '/auth/signin'; // 👈 Redirect login
        }
        return Promise.reject(error);
      }
    );

    return () => {
      axiosInstance.interceptors.response.eject(interceptor);
    };
  }, []);

  const signOut = () => {
    localStorage.removeItem('accessToken');
    setUser(null);
    window.location.href = '/auth/signin';
  };

  return (
    <AuthContext.Provider value={{ user, loading, signOut }}>
      {children}
    </AuthContext.Provider>
  );
};

// Hook để dùng Auth
export const useAuth = () => useContext(AuthContext);
