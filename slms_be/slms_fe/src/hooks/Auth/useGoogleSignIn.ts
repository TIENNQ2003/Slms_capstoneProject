import { useGoogleLogin } from '@react-oauth/google';
import axios from 'axios';

import { message, notification } from 'antd';
import { useNavigate } from 'react-router-dom';
import axiosInstance from '../../configs/AxiosConfig';
import { PATH_DASHBOARD } from '../../constants/routes';

export const useGoogleSignIn = () => {
  const navigate = useNavigate();

  return useGoogleLogin({
    onSuccess: async ({ access_token }) => {
      try {
        const userInfo = await axios.get(
          'https://www.googleapis.com/oauth2/v3/userinfo',
          {
            headers: {
              Authorization: `Bearer ${access_token}`,
            },
          }
        );

        const googleUser = userInfo.data;

        const loginResponse = await axiosInstance.post(
          '/auth/sign-in-google',
          {
            accessToken: access_token,
            email: googleUser.email,
            name: googleUser.name,
            sub: googleUser.sub,
            picture: googleUser.picture,
            locale: googleUser.locale,
          },
          { validateStatus: (status) => status < 500 }
        );

        if (loginResponse.data.statusCode === '404') {
          notification.error({
            message: 'Lỗi đăng nhập',
            description:
              loginResponse.data?.message || 'Không thể đăng nhập bằng Google!',
          });
          return;
        }

        const { accessToken, email } = loginResponse.data.data;

        localStorage.setItem('accessToken', accessToken);

        message.success(`Xin chào, ${email}!`);

        navigate(PATH_DASHBOARD.default, { replace: true });
      } catch {
        message.error('Đăng nhập Google thất bại!');
      }
    },
    onError: () => {
      message.error('Google login bị hủy hoặc thất bại!');
    },
  });
};
