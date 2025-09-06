import React from 'react';
import { Space, Typography } from 'antd';
import { WalletOutlined } from '@ant-design/icons';

const { Title, Text } = Typography;

export const WalletHeader: React.FC = () => (
  <Space direction="vertical" size={0}>
    <Title level={2}>
      <WalletOutlined /> Ví của tôi
    </Title>
    <Text type="secondary">
      Quản lý tài khoản và theo dõi giao dịch một cách dễ dàng
    </Text>
  </Space>
);
