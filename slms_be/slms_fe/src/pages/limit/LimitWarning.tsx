import React from 'react';
import { Alert, Button, Typography } from 'antd';
import WarningIcon from '@mui/icons-material/Warning';
import './LimitWarnig.css';

const { Text } = Typography;

const today = new Date().toISOString().split('T')[0];

const LimitWarning: React.FC = () => {
  return (
    <Alert
      type="error"
      showIcon
      icon={<WarningIcon />}
      message={
        <div
          style={{
            display: 'flex',
            flexDirection: 'column',
            gap: 8,
          }}
        >
          <Text strong style={{ fontSize: 16, color: '#fff' }}>
            Đã đạt đến giới hạn dùng thử dịch vụ của chúng tôi Bạn chỉ có thể
            xem dữ liệu mà bạn đã thu thập từ trước
          </Text>
          <Text style={{ color: '#fff' }}>
            Bạn đã đạt đến giới hạn giới hạn dùng thử dịch vụ và do đó các dịch
            vụ của chúng tôi đã bị hạn chế. Để tiếp tục sử dụng dịch vụ, vui
            lòng tăng giới hạn sử dụng tùy chỉnh của bạn hoặc đợi đến kỳ thanh
            toán tiếp theo, bắt đầu từ{' '}
            <Text strong style={{ color: '#fff' }}>
              {today}
            </Text>
            .
          </Text>
          <div>
            <Button
              type="primary"
              danger
              style={{ background: '#ff6f4f', borderColor: '#ff6f4f' }}
              onClick={() => {
                window.location.href = `${
                  import.meta.env.VITE_FE_BASE_URL
                }/wallet`;
              }}
            >
              Nâng cấp
            </Button>
          </div>
        </div>
      }
      style={{
        background: '#aa3229',
        border: '1px solid #ff4d4f',
        color: '#fff',
        padding: 20,
        borderRadius: 8,
        maxWidth: '100%',
        margin: '20px auto',
      }}
    />
  );
};

export default LimitWarning;
