import { Button, Col, Flex, Form, Input, message, Row, Typography } from 'antd';
import { useNavigate } from 'react-router-dom';
import { useState } from 'react';
import axiosInstance from '../../configs/AxiosConfig';
import { VideoBackground } from './VideoBackground';

const { Title, Text } = Typography;

type FieldType = {
  email?: string;
};

export const PasswordResetPage = () => {
  // const isMobile = useMediaQuery({ maxWidth: 769 });
  const navigate = useNavigate();
  const [loading, setLoading] = useState(false);

  const onFinish = async (values: FieldType) => {
    setLoading(true);
    try {
      const response = await axiosInstance.post(
        `auth/forgot-password`,
        JSON.stringify({ email: values.email })
      );

      if (response.data.statusCode === '400') {
        message.error('Vui lòng nhập gmail của bạn!');
        return;
      }

      if (response.data.statusCode === '404') {
        message.error('Email này không tồn tại. Vui lòng kiểm tra lại!');
        return;
      }

      if (response.data.statusCode === '200') {
        message.success(
          'Gửi thành công! Hãy về màn đăng nhập để đăng nhập lại!'
        );
      } else if (response.data.statusCode === '404') {
        message.error('Không tìm thấy tài khoản trong hệ thống');
      } else {
        message.error('Đã xảy ra lỗi khi đổi mật khẩu');
      }
    } catch (error) {
      message.error('Đã xảy ra lỗi khi kết nối máy chủ');
    } finally {
      setLoading(false);
    }
  };

  const onFinishFailed = (errorInfo: any) => {
    console.log('Failed:', errorInfo);
  };

  return (
    <div
      style={{ position: 'relative', minHeight: '100vh', overflow: 'hidden' }}
    >
      <VideoBackground />

      {/* 🔹 Centered Form */}
      <Row justify="center" align="middle" style={{ minHeight: '100vh' }}>
        <Col xs={22} sm={16} md={12} lg={8}>
          <Flex
            vertical
            align="center"
            justify="center"
            gap="middle"
            style={{
              background: 'rgba(255, 255, 255, 0.9)',
              padding: '2rem',
              borderRadius: '8px',
              boxShadow: '0 8px 24px rgba(0,0,0,0.2)',
            }}
          >
            <Title level={2} className="m-0">
              Quên mật khẩu
            </Title>
            <Text>Nhập email của bạn để lấy lại mật khẩu mới.</Text>

            <Form
              name="reset-password-form"
              layout="vertical"
              initialValues={{ remember: true }}
              onFinish={onFinish}
              onFinishFailed={onFinishFailed}
              autoComplete="off"
              requiredMark={false}
              style={{ width: '100%', opacity: 1 }}
            >
              <Form.Item<FieldType>
                label="Email"
                name="email"
                rules={[
                  { required: true, message: 'Vui lòng nhập email' },
                  {
                    type: 'email',
                    message: 'Email đang nhập không đúng định dạng',
                  },
                ]}
              >
                <Input size="large" />
              </Form.Item>

              <Form.Item>
                <Flex align="center" gap="small" justify="center">
                  <Button
                    type="primary"
                    htmlType="submit"
                    size="middle"
                    loading={loading}
                  >
                    Gửi
                  </Button>
                  <Button
                    type="text"
                    size="middle"
                    onClick={() => navigate('/auth/signin')}
                    disabled={loading}
                  >
                    Quay lại
                  </Button>
                </Flex>
              </Form.Item>
            </Form>
          </Flex>
        </Col>
      </Row>
    </div>
  );
};
