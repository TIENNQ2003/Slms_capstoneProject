import React from 'react';
import { Tag } from 'antd';
import {
  CheckCircleOutlined,
  CloseCircleOutlined,
  HistoryOutlined,
} from '@ant-design/icons';
import { TransactionStatus } from '../../types/wallet/interface/wallet.interface';

interface Props {
  status: TransactionStatus;
}

export const TransactionStatusTag: React.FC<Props> = ({ status }) => {
  const statusConfig = {
    completed: {
      color: 'green',
      text: 'Thành công',
      icon: <CheckCircleOutlined />,
    },
    pending: { color: 'orange', text: 'Đang xử lý', icon: <HistoryOutlined /> },
    failed: { color: 'red', text: 'Thất bại', icon: <CloseCircleOutlined /> },
  };

  const config = statusConfig[status] || statusConfig.pending;
  return (
    <Tag color={config.color} icon={config.icon}>
      {config.text}
    </Tag>
  );
};
