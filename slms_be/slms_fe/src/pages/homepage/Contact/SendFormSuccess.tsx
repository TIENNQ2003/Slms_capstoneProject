import React from 'react';
import { Button, Typography } from 'antd';
import { CheckCircleTwoTone } from '@ant-design/icons';
import { useNavigate } from 'react-router-dom';
import { HeaderBar } from '../HeaderBar';

const { Title, Paragraph } = Typography;

export const SuccessScreen: React.FC = () => {
  const navigate = useNavigate();

  const handleBack = () => {
    navigate('/homepage');
  };

  return (
    <>
      <HeaderBar />
      <div
        style={{
          padding: '60px 20px',
          textAlign: 'center',
          backgroundColor: '#fff',
        }}
      >
        <CheckCircleTwoTone twoToneColor="#52c41a" style={{ fontSize: 80 }} />
        <Title level={2} style={{ marginTop: 24, color: '#166fe5' }}>
          Chúng tôi đã nhận thông tin!
        </Title>
        <Paragraph style={{ fontSize: 16, maxWidth: 600, margin: '0 auto' }}>
          Cám ơn Quý Khách hàng đã để lại thông tin, bộ phận chăm sóc khách hàng
          của chúng tôi sẽ sớm liên hệ để tư vấn.
        </Paragraph>
        <Button
          type="primary"
          size="large"
          onClick={handleBack}
          style={{ marginTop: 32 }}
        >
          Quay lại
        </Button>
      </div>
    </>
  );
};
