import React, { useState } from 'react';
import { Form, Input, Button, Row, Col, Typography, Card, message } from 'antd';
import { PhoneOutlined } from '@ant-design/icons';
import { useNavigate } from 'react-router-dom';

import CustomImage from '../../../assets/homepage/section/Custom.jpg'; // hình ảnh bên trái
import axiosInstance from '../../../configs/AxiosConfig';

const { Title, Text } = Typography;
const { TextArea } = Input;

const RegistrationForm = () => {
  const [form] = Form.useForm();
  const [loading, setLoading] = useState(false);
  const navigate = useNavigate();

  const handleSubmit = async (values) => {
    try {
      const payload = {
        fullName: values.fullName,
        email: values.email,
        detailDemand: values.detailDemand,
        company: values.company,
        position: values.position,
        phoneNumber: values.phoneNumber,
      };

      setLoading(true);
      const response = await axiosInstance.post(
        '/Consultation/consultation',
        payload
      );
      setLoading(false);

      if (response.data?.statusCode === '200') {
        navigate('/send-form-success');
      } else {
        message.error('Đăng ký không thành công. Vui lòng thử lại.');
      }
    } catch (error) {
      setLoading(false);
      console.error(error);
      message.error('Đã xảy ra lỗi khi gửi thông tin.');
    }
  };

  return (
    <div
      style={{
        padding: '40px 20px',
        background: '#f8f9fa',
        minHeight: '100vh',
      }}
    >
      <Row gutter={[48, 32]} justify="center">
        {/* Left: Contact Info */}
        <Col xs={24} lg={10}>
          <div style={{ textAlign: 'center', marginBottom: '40px' }}>
            <div
              style={{
                width: '60px',
                height: '60px',
                background: '#166fe5',
                borderRadius: '12px',
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center',
                margin: '0 auto 24px',
                boxShadow: '0 4px 12px rgba(22, 111, 229, 0.3)',
              }}
            >
              <PhoneOutlined style={{ fontSize: '28px', color: 'white' }} />
            </div>

            <Title level={2} style={{ color: '#333', marginBottom: '16px' }}>
              Thông tin liên hệ
            </Title>

            <Text
              style={{
                fontSize: '16px',
                color: '#666',
                lineHeight: '1.6',
                display: 'block',
                marginBottom: '32px',
              }}
            >
              Bạn muốn cải thiện hoạt động truyền thông thương hiệu trên các nền
              tảng mạng xã hội và hoạt động thương mại, vui lòng liên hệ với
              chúng tôi.
            </Text>

            <div style={{ marginBottom: '16px' }}>
              <Text
                style={{
                  fontSize: '24px',
                  fontWeight: 'bold',
                  color: '#166fe5',
                }}
              >
                0964.899.003
              </Text>
            </div>

            <Text style={{ fontSize: '16px', color: '#666' }}>hoặc</Text>

            <div className="text-center" style={{ marginTop: 32 }}>
              slms2025@gmail.com
            </div>
          </div>
        </Col>

        {/* Right: Registration Form */}
        <Col xs={24} lg={14}>
          <Card
            style={{
              borderRadius: '16px',
              boxShadow: '0 8px 32px rgba(0, 0, 0, 0.1)',
              border: 'none',
            }}
          >
            <Title level={3} style={{ color: '#333', marginBottom: '24px' }}>
              Đăng ký
            </Title>

            <Form
              layout="vertical"
              form={form}
              onFinish={handleSubmit}
              requiredMark="optional"
            >
              <Row gutter={16}>
                <Col xs={24} md={12}>
                  <Form.Item
                    name="fullName"
                    label="Họ và tên*"
                    rules={[
                      { required: true, message: 'Vui lòng nhập họ và tên' },
                    ]}
                  >
                    <Input size="large" />
                  </Form.Item>
                </Col>
                <Col xs={24} md={12}>
                  <Form.Item
                    name="email"
                    label="Email công việc*"
                    rules={[
                      { required: true, message: 'Vui lòng nhập email' },
                      { type: 'email', message: 'Email không hợp lệ' },
                    ]}
                  >
                    <Input size="large" />
                  </Form.Item>
                </Col>
              </Row>

              <Row gutter={16}>
                <Col xs={24} md={12}>
                  <Form.Item
                    name="phoneNumber"
                    label="Số điện thoại*"
                    rules={[
                      {
                        required: true,
                        message: 'Vui lòng nhập số điện thoại',
                      },
                    ]}
                  >
                    <Input size="large" />
                  </Form.Item>
                </Col>
                <Col xs={24} md={12}>
                  <Form.Item
                    name="position"
                    label="Chức danh*"
                    rules={[
                      { required: true, message: 'Vui lòng nhập chức danh' },
                    ]}
                  >
                    <Input size="large" />
                  </Form.Item>
                </Col>
              </Row>

              <Form.Item
                name="company"
                label="Công ty*"
                rules={[
                  { required: true, message: 'Vui lòng nhập tên công ty' },
                ]}
              >
                <Input size="large" />
              </Form.Item>

              <Form.Item
                name="detailDemand"
                label="Nhu cầu cụ thể*"
                rules={[{ required: true, message: 'Vui lòng nhập nhu cầu' }]}
              >
                <TextArea rows={4} />
              </Form.Item>

              <div
                style={{
                  background: '#f0f8ff',
                  padding: '16px',
                  borderRadius: '8px',
                  border: '1px solid #d6eaff',
                  marginBottom: '16px',
                  textAlign: 'center',
                }}
              >
                <Text style={{ color: '#1890ff' }}>protected by reCAPTCHA</Text>
                <br />
                <Text style={{ fontSize: '12px', color: '#666' }}>
                  Privacy - Terms
                </Text>
              </div>

              <Form.Item>
                <Button
                  type="primary"
                  htmlType="submit"
                  loading={loading}
                  style={{
                    width: '200px',
                    height: '48px',
                    borderRadius: '8px',
                    fontSize: '16px',
                    fontWeight: '500',
                    background: '#166fe5',
                    borderColor: '#166fe5',
                  }}
                >
                  Gửi thông tin
                </Button>
              </Form.Item>
            </Form>
          </Card>
        </Col>
      </Row>
    </div>
  );
};

export default RegistrationForm;
