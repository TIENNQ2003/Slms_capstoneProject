import React from 'react';
import { Card, Avatar, Space, Typography } from 'antd';
import { PaymentMethod } from '../../types/wallet/interface/wallet.interface';
import './General.css';

const { Title, Text } = Typography;

interface Props {
  method: PaymentMethod;
  onClick: (method: PaymentMethod) => void;
}

export const PaymentMethodCard: React.FC<Props> = ({ method, onClick }) => (
  <Card
    hoverable
    className="payment-method-card"
    onClick={() => onClick(method)}
  >
    <Space direction="vertical" align="center" style={{ width: '100%' }}>
      <Avatar size={48} icon={method.icon} />
      <Title level={5}>{method.name}</Title>
      <Text type="secondary" style={{ textAlign: 'center' }}>
        {method.description}
      </Text>
    </Space>
  </Card>
);
