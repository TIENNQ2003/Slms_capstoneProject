import axios from 'axios';
import { isTokenValid } from '../helper/Auth';
import { notification } from 'antd';
import { queryClient } from './queryClient';
const axiosInstance = axios.create({
  baseURL: `${import.meta.env.VITE_API_SECRET}/api`,
  headers: {
    'Content-Type': 'application/json',
  },
});

// axiosInstance.interceptors.request.use(
//   (config) => {
//     const token = localStorage.getItem('accessToken');

//     if (token) {
//       config.headers['Authorization'] = `Bearer ${token}`;
//     }
//     return config;
//   },
//   (error) => Promise.reject(error)
// );

axiosInstance.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('accessToken');
    if (token && !isTokenValid(token)) {
      localStorage.removeItem('accessToken');

      queryClient.clear();

      window.location.href = '/auth/signin';

      notification.warning({
        message: 'Phiên đăng nhập đã hết hạn',
        description: 'Vui lòng đăng nhập lại để tiếp tục.',
      });

      return Promise.reject(new Error('Token expired'));
    }
    if (token) {
      config.headers['Authorization'] = `Bearer ${token}`;
    }
    return config;
  },
  (error) => Promise.reject(error)
);

axiosInstance.interceptors.response.use(
  (response) => response,
  (error) => {
    const status = error?.response?.status;

    if (status === 401) {
      // hasShown401 = true;

      localStorage.removeItem('accessToken');

      window.location.href = '/auth/signin';
    }

    return Promise.reject(error);
  }
);

export default axiosInstance;
