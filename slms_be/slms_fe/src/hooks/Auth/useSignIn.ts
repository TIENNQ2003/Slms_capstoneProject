import { useState } from 'react';
import { message, notification } from 'antd';
import { useNavigate } from 'react-router-dom';
import { PATH_DASHBOARD, PATH_MANAGEMENT } from '../../constants/routes';
import axiosInstance from '../../configs/AxiosConfig';
import { AUTH_ERROR_MESSAGE } from '../../constants/message-error';

export const useSignIn = () => {
  const [loading, setLoading] = useState(false);
  const navigate = useNavigate();

  const signIn = async (email: string, password: string) => {
    try {
      setLoading(true);

      const response = await axiosInstance.post(
        '/auth/sign-in',
        { email, password },
        { validateStatus: (status) => status < 500 }
      );

      if (response.data.statusCode === '400') {
        const errorMessage = response.data.message;

        if (errorMessage == AUTH_ERROR_MESSAGE.AUTH_SIGN_IN_GOOGLE) {
          notification.error({
            message: 'Lỗi đăng nhập',
            description:
              'Tài khoản này được đăng ký bằng Google. Vui lòng sử dụng đăng nhập Google!',
          });
          return;
        }

        if (errorMessage == AUTH_ERROR_MESSAGE.ERROR_PASSWORD) {
          notification.error({
            message: 'Lỗi đăng nhập',
            description: 'Tài khoản hoặc mật khẩu không đúng. Vui lòng nhập lại',
          });
          return;
        }
      }

      if (response.data.statusCode === '404') {
        notification.error({
          message: 'Lỗi đăng nhập',
          description: 'Email không tồn tại. Vui lòng thử lại!',
        });
        return;
      }

      if (response.data.statusCode === '200') {
        const {
          accessToken,
          email: returnedEmail,
          isAdmin,
        } = response.data.data;

        localStorage.setItem('accessToken', accessToken);

        localStorage.setItem('isAdmin', isAdmin);
        // 👈 Thêm dòng này
        message.success(`Xin chào, ${returnedEmail}!`);

        if (isAdmin == 1) {
          navigate(PATH_MANAGEMENT.users, { replace: true });
          return;
        }

        // const redirectPath =
        //   isAdmin == 1 ? PATH_MANAGEMENT.revenue : PATH_DASHBOARD.default;

        navigate(PATH_DASHBOARD.default, { replace: true });
      }
    } catch (error) {
      notification.error({
        message: 'Lỗi đăng nhập',
        description:
          'Xin lỗi, đã xảy ra sự cố khi đăng nhập. Vui lòng thử lại!',
      });
      throw error;
    } finally {
      setLoading(false);
    }
  };

  return { signIn, loading };
};
