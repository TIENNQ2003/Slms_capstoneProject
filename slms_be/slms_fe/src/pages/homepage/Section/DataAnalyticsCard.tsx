import React from 'react';
import { Button, Card, Typography, Row, Col } from 'antd';
import dataAnalytic from '../../../assets/homepage/section/DataAnalytic.jpg';
import ViewMoreButton from './ViewDetailButton';

const { Title, Text } = Typography;

const DataAnalyticsCard = () => {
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
        <Col xs={24} md={12}>
          <div className="text-center">
            <img
              src={dataAnalytic}
              alt="Data Analytics Illustration"
              style={{
                width: '100%',
                maxWidth: '400px',
                height: 'auto',
                borderRadius: '12px',
              }}
            />
          </div>
        </Col>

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
              Dữ liệu luôn được cập nhật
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
              Luôn cập nhật theo thời gian thực các hoạt động truyền thông từ đa
              dạng nguồn: tin tức trực tuyến, mạng xã hội, báo in, truyền hình,
              phát thanh và các phương tiện quảng bá ngoài trời (OOH) như
              billboard, màn hình LED, v.v.
            </Text>

            <ViewMoreButton />
          </div>
        </Col>
      </Row>
    </Card>
  );
};

export default DataAnalyticsCard;
