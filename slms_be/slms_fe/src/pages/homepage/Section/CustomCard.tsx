import React from 'react';
import { Button, Card, Typography, Row, Col } from 'antd';
import { ArrowRightOutlined } from '@ant-design/icons';
import CustomImage from '../../../assets/homepage/section/Custom.jpg';
import ViewMoreButton from './ViewDetailButton';

const { Title, Text } = Typography;

const CustomCard = () => {
  return (
    <Card
      className="w-full max-w-4xl mx-auto"
      style={{
        backgroundColor: '#f8f9fa',
        border: 'none',
        borderRadius: '16px',
        padding: '32px',
        boxShadow: '0 4px 20px rgba(0, 0, 0, 0.08)',
      }}
    >
      <Row align="middle" gutter={[48, 24]}>
        {/* Illustration Section */}

        {/* Content Section */}
        <Col xs={24} md={12}>
          <div className="space-y-4">
            <Title
              level={2}
              style={{
                color: '#1a1a1a',
                fontSize: '28px',
                fontWeight: '600',
                marginBottom: '16px',
                lineHeight: '1.3',
              }}
            >
              Tuỳ biến tối ưu theo nhu cầu
            </Title>

            <Text
              style={{
                color: '#666666',
                fontSize: '16px',
                lineHeight: '1.6',
                display: 'block',
                marginBottom: '24px',
              }}
            >
              Hệ thống cung cấp các giải pháp thu thập và phân tích dữ liệu được
              tùy biến theo từng doanh nghiệp, kết hợp giữa công nghệ hiện đại
              và sự thấu hiểu bối cảnh địa phương, giúp tối ưu hóa quá trình ra
              quyết định.
            </Text>
            <ViewMoreButton />
          </div>
        </Col>

        <Col xs={24} md={12}>
          <div className="text-center">
            <img
              src={CustomImage}
              alt="Data Analytics Illustration"
              style={{
                width: '100%',
                maxWidth: '500px',
                height: 'auto',
                borderRadius: '2px',
              }}
            />
          </div>
        </Col>
      </Row>
    </Card>
  );
};

export default CustomCard;
