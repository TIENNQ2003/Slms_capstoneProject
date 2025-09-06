import React from 'react';
import { Alert } from 'antd';
import { SafetyOutlined } from '@ant-design/icons';

export const SecurityAlert: React.FC = () => (
  <Alert
    message="Bảo mật cao"
    description="Thông tin thẻ của bạn được mã hóa và bảo vệ theo tiêu chuẩn PCI DSS"
    type="info"
    icon={<SafetyOutlined />}
    showIcon
    className="security-alert"
  />
);
