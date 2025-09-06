import React from 'react';
import { Layout, Row, Col, Typography, Space } from 'antd';
import { FacebookFilled, LinkedinFilled } from '@ant-design/icons';
import { useNavigate } from 'react-router-dom';

const { Footer: AntFooter } = Layout;
const { Title, Text, Link } = Typography;

const Footer: React.FC = () => {
  const navigate = useNavigate();

  const navigateTo = (path: string) => () => navigate(path);

  return (
    <AntFooter style={{ background: '#f9fbfd', padding: '40px 60px 20px' }}>
      <Row gutter={[32, 32]}>
        {/* Cột 1 */}
        <Col xs={24} sm={12} md={6}>
          <Title level={5}>Giới thiệu</Title>
          <Space direction="vertical">
            <Text onClick={navigateTo('/about')} style={{ cursor: 'pointer' }}>
              Về chúng tôi
            </Text>
            <Text
              onClick={navigateTo('/industry-report')}
              style={{ cursor: 'pointer' }}
            >
              Báo cáo ngành
            </Text>
            <Text
              onClick={navigateTo('/contact-us')}
              style={{ cursor: 'pointer' }}
            >
              Liên hệ
            </Text>
          </Space>
        </Col>

        {/* Cột 2 */}
        <Col xs={24} sm={12} md={6}>
          <Title level={5}>Tăng hiệu quả truyền thông</Title>
          <Space direction="vertical">
            <Text>Giám sát nội dung truyền thông theo thời gian thực</Text>
            <Text>Phân tích hiệu quả các kênh truyền thông</Text>
            <Text>Thu thập dữ liệu từ báo chí, mạng xã hội, diễn đàn</Text>
          </Space>
        </Col>

        {/* Cột 3 */}
        <Col xs={24} sm={12} md={6}>
          <Title level={5}>Tăng cường hiệu quả thu thập dữ liệu</Title>
          <Space direction="vertical">
            <Text>Tự động hóa quy trình thu thập dữ liệu</Text>
            <Text>Phân tích & giám sát dữ liệu đa nền tảng</Text>
            <Text>Kết nối & tổng hợp thông tin theo thời gian thực</Text>
          </Space>
        </Col>

        {/* Cột 4 */}
        <Col xs={24} sm={12} md={6}>
          <Title level={5}>Tối ưu hoạt động kinh doanh</Title>
          <Space direction="vertical">
            <Text>Trích xuất insight từ dữ liệu</Text>
            <Text>Tối ưu hóa chiến lược marketing</Text>
            <Text>Ra quyết định dựa trên dữ liệu</Text>
          </Space>
        </Col>
      </Row>

      {/* Logo + Chính sách + Mạng xã hội */}
      <div style={{ textAlign: 'center', marginTop: 40 }}>
        <br />
        <Link href="/privacy-policy">Chính sách bảo mật</Link>
        <div style={{ marginTop: 16 }}>
          <Space size="large">
            <a
              href="https://facebook.com"
              target="_blank"
              rel="noopener noreferrer"
            >
              <FacebookFilled style={{ fontSize: 24, color: '#3b5998' }} />
            </a>
            <a
              href="https://linkedin.com"
              target="_blank"
              rel="noopener noreferrer"
            >
              <LinkedinFilled style={{ fontSize: 24, color: '#0077b5' }} />
            </a>
          </Space>
        </div>
        <Text type="secondary" style={{ marginTop: 12, display: 'block' }}>
          Bản quyền thuộc về © 2025. Được phát triển bởi SLMS Team.
        </Text>
      </div>
    </AntFooter>
  );
};

export default Footer;
