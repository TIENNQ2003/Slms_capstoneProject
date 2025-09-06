// src/pages/Unauthorized.tsx
import React from 'react';
import { Result, Button } from 'antd';
import { useNavigate } from 'react-router-dom';

const Unauthorized = () => {
  const navigate = useNavigate();
  return (
    <Result
      status="404"
      title="404-Không tìm thấy trang"
      subTitle="Xin lỗi, trang mà bạn đang tìm hiện không tồn tại!"
      extra={
        <Button type="primary" onClick={() => navigate('/homepage')}>
          Quay lại trang chủ
        </Button>
      }
    />
  );
};

export default Unauthorized;
