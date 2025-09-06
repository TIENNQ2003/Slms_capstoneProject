import { useEffect, useRef } from 'react';
import { useLocation, useNavigate } from 'react-router-dom';
import { message } from 'antd';
import { jwtDecode } from 'jwt-decode';

interface JwtPayload {
  exp: number; // Unix timestamp (giây)
}

const AuthChecker = () => {
  const navigate = useNavigate();

  const location = useLocation();

  const hasRedirectedRef = useRef(false);

  const timeoutRef = useRef<NodeJS.Timeout | null>(null);

  // Hàm xử lý khi token hết hạn
  const handleTokenExpired = () => {
    if (location.pathname !== '/auth/signin' && !hasRedirectedRef.current) {
      hasRedirectedRef.current = true;

      message.warning('Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.');

      localStorage.removeItem('accessToken');

      navigate('/auth/signin', { replace: true });
    }
  };

  // Hàm lên lịch logout theo thời gian hết hạn token
  const scheduleTokenExpiryCheck = () => {
    const token = localStorage.getItem('accessToken');
    if (!token) return;

    try {
      const decoded = jwtDecode<JwtPayload>(token);

      const now = Date.now() / 1000; // giây

      const timeLeft = decoded.exp - now;

      if (timeLeft <= 0) {
        handleTokenExpired();
      } else {
        if (timeoutRef.current) clearTimeout(timeoutRef.current);
        timeoutRef.current = setTimeout(() => {
          handleTokenExpired();
        }, timeLeft * 1000);
      }
    } catch (error) {
      console.warn('Không thể decode token:', error);
    }
  };

  useEffect(() => {
    const token = localStorage.getItem('accessToken');

    // Nếu có token mà đang ở màn /auth/signin → chuyển hướng sang dashboard
    if (token) {
      try {
        const decoded = jwtDecode<JwtPayload>(token);

        const isExpired = decoded.exp < Date.now() / 1000;

        if (!isExpired && location.pathname === '/auth/signin') {
          hasRedirectedRef.current = true;

          message.success('Đăng nhập thành công từ tab khác.');

          navigate('/dashboards/default', { replace: true });
        }
      } catch (error) {
        console.warn('Không thể decode token khi khởi tạo:', error);
      }
    }

    // Lên lịch theo thời gian token hết hạn
    scheduleTokenExpiryCheck();

    // Lắng nghe sự kiện thay đổi token từ tab khác
    const handleStorageChange = (e: StorageEvent) => {
      if (e.key === 'accessToken') {
        hasRedirectedRef.current = false;

        // Logout từ tab khác
        if (e.oldValue && !e.newValue) {
          if (location.pathname !== '/auth/signin') {
            message.warning('Bạn đã đăng xuất khỏi một tab khác.');
            navigate('/auth/signin', { replace: true });
          }
        }

        // Login từ tab khác
        if (!e.oldValue && e.newValue && location.pathname === '/auth/signin') {
          message.success('Đăng nhập thành công từ tab khác.');
          navigate('/dashboards/default', { replace: true });
        }

        // Lên lịch lại timeout nếu token mới
        scheduleTokenExpiryCheck();
      }
    };

    window.addEventListener('storage', handleStorageChange);

    return () => {
      if (timeoutRef.current) clearTimeout(timeoutRef.current);
      window.removeEventListener('storage', handleStorageChange);
    };
  }, [location.pathname, navigate]);

  return null;
};

export default AuthChecker;
