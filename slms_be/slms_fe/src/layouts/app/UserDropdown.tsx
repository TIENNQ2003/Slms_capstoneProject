import { Dropdown, Flex, message } from 'antd';
import {
  LogoutOutlined,
  QuestionOutlined,
  SettingOutlined,
  UserOutlined,
} from '@ant-design/icons';
import { useNavigate } from 'react-router-dom';

import { useState } from 'react';
import styles from '../../styles/hoverable.module.css';
import axiosInstance from '../../configs/AxiosConfig';
import { PATH_LANDING } from '../../constants';

export const UserDropdown = () => {
  const navigate = useNavigate();
  const [userName, setUserName] = useState('User');

  const items = [
    { key: 'profile', label: 'Hồ sơ', icon: <UserOutlined /> },
    { key: 'settings', label: 'Cài đặt', icon: <SettingOutlined /> },
    { key: 'help', label: 'Trợ giúp', icon: <QuestionOutlined /> },
    { type: 'divider' },
    {
      key: 'logout',
      label: 'Đăng xuất',
      icon: <LogoutOutlined />,
      danger: true,
      onClick: async () => {
        message.loading('Đang đăng xuất...', 0);
        try {
          await axiosInstance.post(`/auth/sign-out`);
          localStorage.removeItem('accessToken');
          message.success('Đăng xuất thành công!');
          navigate(PATH_LANDING.root);
        } catch {
          message.error('Đăng xuất thất bại!');
        }
      },
    },
  ];

  return (
    <Dropdown menu={{ items }} trigger={['click']}>
      <Flex align="center" className={styles.hoverable}>
        <span>{userName}</span>
        <img
          src="/me.jpg"
          alt="user"
          height={36}
          width={36}
          style={{ borderRadius: 8 }}
        />
      </Flex>
    </Dropdown>
  );
};
