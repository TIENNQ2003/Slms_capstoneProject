// components/CallToActionSection.tsx
import React from 'react';
import { Button, Typography } from 'antd';
import { PhoneOutlined, SendOutlined } from '@ant-design/icons';
import { useNavigate } from 'react-router-dom';

const { Title } = Typography;

export const CallToActionSection: React.FC = () => {
  const navigate = useNavigate();

  return (
    <div
      style={{
        background: 'linear-gradient(to bottom, #2aa5f7, #198edc)',
        padding: '60px 20px',
        textAlign: 'center',
        color: '#fff',
      }}
    >
      <Title
        level={2}
        style={{
          color: 'white',
          fontWeight: 700,
          marginBottom: 30,
        }}
      >
        Nâng tầm thương hiệu với những giải pháp thu thập dữ liệu
      </Title>

      <div
        style={{
          display: 'flex',
          justifyContent: 'center',
          gap: 20,
          flexWrap: 'wrap',
        }}
      >
        <Button
          icon={<SendOutlined />}
          type="default"
          size="large"
          style={{
            // borderColor: '#fff',
            // color: '#fff',
            fontWeight: 600,
            padding: '0 24px',
            height: 48,
          }}
          onClick={() => {
            navigate('/contact-us');
          }}
        >
          LIÊN HỆ
        </Button>

        <Button
          icon={<PhoneOutlined />}
          size="large"
          style={{
            backgroundColor: '#8cd478',
            color: '#fff',
            fontWeight: 600,
            border: 'none',
            padding: '0 24px',
            height: 48,
          }}
          href="tel:0932796882"
        >
          0964.899.003
        </Button>
      </div>
    </div>
  );
};
