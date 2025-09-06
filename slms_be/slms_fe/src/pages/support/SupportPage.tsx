import React from 'react';
import { Typography, Card, Form, Input, Button, message } from 'antd';
import { useNavigate } from 'react-router-dom';
import axiosInstance from '../../configs/AxiosConfig';

const { Title, Paragraph } = Typography;

const SupportPage: React.FC = () => {
  const navigate = useNavigate();

  const onFinish = async (values: any) => {
    const payload = {
      email: values.email,
      detailDemand: values.detailDemand,
      phoneNumber: values.phoneNumber,
    };

    try {
      const response = await axiosInstance.post(
        '/Consultation/supported-form',
        payload
      );

      if (response.data?.statusCode === '200') {
        message.success('Gửi yêu cầu hỗ trợ thành công');
        navigate('/success-support');
      } else {
        message.error('Gửi yêu cầu thất bại. Vui lòng thử lại.');
      }
    } catch (error) {
      message.error('Đã xảy ra lỗi khi gửi yêu cầu hỗ trợ. Vui lòng thử lại.');
    }
  };

  return (
    <div
      style={{
        background: '#f5f9ff',
        minHeight: '100vh',
        display: 'flex',
        justifyContent: 'center',
        alignItems: 'center', // căn giữa cả chiều dọc
        padding: 0, // bỏ padding ngoài cùng
        overflow: 'hidden', // ngăn scroll
      }}
    >
      <Card
        style={{ maxWidth: 800, borderRadius: 12 }}
        bodyStyle={{ padding: 32 }}
      >
        <Title level={2} style={{ color: '#166fe5' }}>
          Trung tâm hỗ trợ khách hàng
        </Title>

        <Paragraph>
          Nếu bạn gặp sự cố kỹ thuật hoặc có thắc mắc về dữ liệu thu thập, hãy
          gửi biểu mẫu dưới đây. Đội ngũ kỹ thuật của chúng tôi sẽ phản hồi
          trong thời gian sớm nhất.
        </Paragraph>

        <Form layout="vertical" onFinish={onFinish}>
          <Form.Item
            label="Số điện thoại"
            name="phoneNumber"
            rules={[
              {
                required: true,
                message: 'Vui lòng nhập số điện thoại',
              },
              {
                pattern: /^[0-9]{10,11}$/,
                message:
                  'Số điện thoại phải là 10 hoặc 11 chữ số và không chứa ký tự khác',
              },
            ]}
          >
            <Input placeholder="Nhập số điện thoại" />
          </Form.Item>
          <Form.Item
            label="Email liên hệ"
            name="email"
            rules={[
              {
                required: true,
                type: 'email',
                message: 'Vui lòng nhập email',
              },
            ]}
          >
            <Input placeholder="Nhập email" />
          </Form.Item>

          <Form.Item
            label="Nội dung hỗ trợ"
            name="detailDemand"
            rules={[{ required: true, message: 'Vui lòng mô tả vấn đề' }]}
          >
            <Input.TextArea
              rows={4}
              placeholder="Mô tả vấn đề bạn đang gặp phải"
            />
          </Form.Item>

          <Form.Item>
            <Button
              type="primary"
              htmlType="submit"
              style={{ background: '#166fe5' }}
            >
              Gửi yêu cầu hỗ trợ
            </Button>
          </Form.Item>
        </Form>
      </Card>
    </div>
  );
};

export default SupportPage;
