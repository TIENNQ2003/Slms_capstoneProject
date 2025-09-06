import React from 'react';
import { Card, Button } from 'antd';
import { useNavigate } from 'react-router-dom';
import CheckCircleIcon from '@mui/icons-material/CheckCircle';

const WalletSuccessPage: React.FC = () => {
  const navigate = useNavigate();

  return (
    <div style={{ padding: 40, display: 'flex', justifyContent: 'center' }}>
      <Card
        style={{ maxWidth: 500, textAlign: 'center' }}
        bordered
        title={<CheckCircleIcon style={{ fontSize: 48, color: '#52c41a' }} />}
      >
        <h2>🎉 Thanh toán thành công!</h2>
        <p>Vui lòng kiểm tra số dư trong ví. Giao dịch của bạn đã hoàn tất!.</p>
        <Button type="primary" size="large" onClick={() => navigate('/wallet')}>
          Quay về
        </Button>
      </Card>
    </div>
  );
};

export default WalletSuccessPage;
