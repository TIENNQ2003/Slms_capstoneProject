import React from 'react';
import { Typography, Row, Col } from 'antd';
import { HeaderBar } from '../HeaderBar';
import contactPage from '../../../assets/homepage/contact/contact_us.jpg';
import RegistrationForm from './RegistrationForm';

const { Title, Text } = Typography;

const ContactUs = () => {
  return (
    <>
      <HeaderBar />
      <div
        style={{
          padding: '60px 40px',
          background: 'linear-gradient(135deg, #f8faff 0%, #e8f2ff 100%)',
          minHeight: '500px',
        }}
      >
        <Row justify="center" align="middle" style={{ minHeight: '400px' }}>
          <Col xs={24} md={12} lg={10}>
            <div style={{ textAlign: 'left', paddingRight: '40px' }}>
              <Title
                level={1}
                style={{
                  color: '#166fe5',
                  fontSize: '50px',
                  fontWeight: '700',
                  marginBottom: '24px',
                  lineHeight: '1.2',
                }}
              >
                Liên hệ với chúng tôi
              </Title>
              <Text
                style={{
                  fontSize: '18px',
                  color: '#6b7280',
                  lineHeight: '1.6',
                  display: 'block',
                }}
              >
                Đội ngũ hệ thống chuyên nghiệp luôn sẵn sàng hỗ trợ và giải đáp
                mọi thắc mắc của bạn.
              </Text>
            </div>
          </Col>

          <Col xs={24} md={12} lg={14}>
            <div
              style={{
                textAlign: 'center',
                position: 'relative',
                paddingLeft: '40px',
              }}
            >
              {/* Placeholder for illustration */}
              <div>
                {/* Background decorative elements */}
                <div />

                <div
                  style={{
                    position: 'absolute',
                    bottom: '30px',
                    left: '30px',
                    width: '40px',
                    height: '40px',
                    background: '#166fe5',
                    borderRadius: '50%',
                    opacity: '0.15',
                  }}
                />

                <div />

                {/* Main illustration placeholder */}
                <div>
                  <div style={{ marginBottom: '8px' }}>
                    {' '}
                    <img
                      src={contactPage}
                      alt="Contact Us Image"
                      style={{
                        width: '100%',
                        maxWidth: '500px',
                        height: 'auto',
                        borderRadius: '2px',
                      }}
                    />
                  </div>
                </div>
              </div>
            </div>
          </Col>
        </Row>
      </div>

      <RegistrationForm />
    </>
  );
};

export default ContactUs;
