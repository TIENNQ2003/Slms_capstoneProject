import React from 'react';
import { Space, Typography } from 'antd';
import { ArrowDownOutlined, ArrowUpOutlined } from '@ant-design/icons';

const { Text } = Typography;

interface Props {
  amount: number;
  type: 'deposit' | 'withdraw' | 'payment';
}

export const TransactionAmount: React.FC<Props> = ({ amount, type }) => {
  const isPositive = amount > 0;
  const icon = isPositive ? <ArrowUpOutlined /> : <ArrowDownOutlined />;
  const className = isPositive ? 'amount-positive' : 'amount-negative';

  return (
    <Space>
      {icon}
      <Text className={className}>
        {isPositive ? '+' : ''}
        {amount.toLocaleString('vi-VN')} VNĐ
      </Text>
    </Space>
  );
};
