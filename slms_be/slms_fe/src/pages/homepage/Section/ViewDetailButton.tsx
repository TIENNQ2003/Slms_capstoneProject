import React from 'react';
import { Button } from 'antd';
import { ArrowRightOutlined } from '@ant-design/icons';
import { useNavigate } from 'react-router-dom';

const ViewMoreButton: React.FC = () => {
  const navigate = useNavigate();

  const handleClick = () => {
    navigate('/auth/signin'); // Navigate to the sign-in page
  };

  return (
    <Button
      size="large"
      style={{
        backgroundColor: '#166fe5',
        borderColor: '#166fe5',
        borderRadius: '8px',
        height: '48px',
        paddingLeft: '24px',
        paddingRight: '24px',
        fontSize: '16px',
        fontWeight: 500,
        display: 'flex',
        alignItems: 'center',
        gap: '8px',
      }}
      onClick={handleClick}
    >
      <span style={{ color: '#fff' }}>XEM THÊM</span>
      <ArrowRightOutlined style={{ fontSize: 16, color: '#fff' }} />
    </Button>
  );
};

export default ViewMoreButton;
