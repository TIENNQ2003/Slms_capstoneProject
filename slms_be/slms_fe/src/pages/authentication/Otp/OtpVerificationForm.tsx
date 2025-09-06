import { useEffect, useState } from 'react';
import {
  Button,
  Form,
  Input,
  Typography,
  message,
  Card,
  Space,
  notification,
} from 'antd';
import {
  MailOutlined,
  ClockCircleOutlined,
  SafetyOutlined,
} from '@ant-design/icons';

import backgroundVideo from '../../../assets/sign_in_background.mp4';

import { useNavigate } from 'react-router-dom';
import './OtpVerificationForm.css';
import axiosInstance from '../../../configs/AxiosConfig';
import { PATH_DASHBOARD } from '../../../constants/routes';
import { AUTH_ERROR_MESSAGE } from '../../../constants/message-error';

const { Title, Text } = Typography;

export const OtpVerificationForm = ({ userData }) => {
  const navigate = useNavigate();
  const [secondsLeft, setSecondsLeft] = useState(120);
  const [loading, setLoading] = useState(false);
  const [resendLoading, setResendLoading] = useState(false);
  const [form] = Form.useForm();

  useEffect(() => {
    if (secondsLeft > 0) {
      const timer = setInterval(() => {
        setSecondsLeft((prev) => {
          if (prev === 1) {
            clearInterval(timer);
            return 0;
          }
          return prev - 1;
        });
      }, 1000);
      return () => clearInterval(timer);
    }
  }, [secondsLeft]);

  const formatTime = (seconds) => {
    const mins = Math.floor(seconds / 60);
    const secs = seconds % 60;
    return `${mins}:${secs.toString().padStart(2, '0')}`;
  };

  const onFinish = async (values) => {
    setLoading(true);
    try {
      const payload = {
        email: userData.email,
        otp: values.otp,
      };

      const response = await axiosInstance.post(
        '/auth/sign-up/verify-otp',
        payload
      );

      if (response.data.statusCode === '400') {
        const errorCode = response.data?.message;

        if (errorCode === AUTH_ERROR_MESSAGE.EXPIRE_OTP) {
          notification.error({
            message: 'Lỗi xác thực',
            description:
              'OTP đã hết hạn hoặc không khả dụng. Vui lòng kiểm tra lại!',
          });
          return;
        }

        if (errorCode === AUTH_ERROR_MESSAGE.INCORRECT_OTP) {
          notification.error({
            message: 'Lỗi xác thực',
            description: 'OTP không đúng. Vui lòng kiểm tra lại!',
          });
          return;
        }
      }

      if (response.data.statusCode === '200') {
        navigate(PATH_DASHBOARD.default);
        message.success('Đăng ký tài khoản thành công!');
      }
    } catch (err) {
      message.error('Mã OTP không chính xác!');
    } finally {
      setLoading(false);
    }
  };

  const handleResendOtp = async () => {
    setResendLoading(true);
    try {
      await axiosInstance.post('/auth/sign-up/request-otp', userData);

      setSecondsLeft(120);
      form.resetFields(['otp']);

      message.success('OTP mới đã được gửi!');
    } catch (err) {
      message.error('Không thể gửi lại OTP!');
    } finally {
      setResendLoading(false);
    }
  };

  return (
    <div className="otp-page-container">
      <video autoPlay loop muted className="otp-background-video">
        <source src={backgroundVideo} type="video/mp4" />
      </video>

      <div className="otp-overlay" />

      <Card className="otp-card" bodyStyle={{ padding: '20px' }}>
        <div style={{ textAlign: 'center', marginBottom: 16 }}>
          <div className="otp-header-icon">
            <SafetyOutlined style={{ fontSize: 20, color: '#fff' }} />
          </div>

          <Title level={3} style={{ marginBottom: 4, fontSize: 18, margin: 0 }}>
            Xác minh OTP
          </Title>

          <div className="otp-email-tag">
            <Text style={{ color: '#1890ff', fontSize: 12 }}>
              <MailOutlined style={{ marginRight: 3 }} />
              {userData.email}
            </Text>
          </div>
        </div>

        <div
          className={`otp-timer-box ${secondsLeft > 0 ? 'active' : 'expired'}`}
        >
          <Text style={{ fontSize: 13, display: 'block', marginBottom: 1 }}>
            {secondsLeft > 0 ? 'Còn hiệu lực:' : 'Đã hết hạn'}
          </Text>
          <Text
            strong
            style={{
              fontSize: 15,
              color: secondsLeft > 0 ? '#ff4d4f' : '#52c41a',
            }}
          >
            <ClockCircleOutlined style={{ marginRight: 3 }} />
            {secondsLeft > 0 ? formatTime(secondsLeft) : 'Hết hạn'}
          </Text>
        </div>

        <Form form={form} onFinish={onFinish} autoComplete="off">
          <Form.Item
            name="otp"
            rules={[
              { required: true, message: 'Vui lòng nhập mã OTP!' },
              { len: 6, message: 'OTP phải có đúng 6 chữ số!' },
              { pattern: /^\d+$/, message: 'OTP chỉ chứa số!' },
            ]}
            style={{ marginBottom: 14 }}
          >
            <Input
              className="otp-input"
              placeholder="Nhập mã OTP (6 số)"
              maxLength={6}
              onChange={(e) => {
                e.target.value = e.target.value.replace(/[^0-9]/g, '');
              }}
            />
          </Form.Item>

          <Space direction="vertical" size={6} style={{ width: '100%' }}>
            <Button
              type="primary"
              htmlType="submit"
              loading={loading}
              disabled={secondsLeft <= 0}
              block
              className="otp-submit-btn"
            >
              {loading ? 'Đang xác minh...' : 'Xác minh'}
            </Button>

            {secondsLeft <= 0 && (
              <Button
                type="default"
                loading={resendLoading}
                onClick={handleResendOtp}
                block
                className="otp-resend-btn"
              >
                {resendLoading ? 'Đang gửi...' : 'Gửi lại OTP'}
              </Button>
            )}
          </Space>
        </Form>

        <div className="otp-help-text">
          <Text type="secondary">Kiểm tra email hoặc thư mục spam</Text>
        </div>
      </Card>
    </div>
  );
};
