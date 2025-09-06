import React, { useEffect, useState } from 'react';
import {
  Modal,
  Row,
  Col,
  Card,
  Typography,
  Button,
  Badge,
  Divider,
  Spin,
  message,
} from 'antd';
import {
  CheckCircleTwoTone,
  CrownTwoTone,
  StarTwoTone,
  ThunderboltTwoTone,
} from '@ant-design/icons';
import axiosInstance from '../../configs/AxiosConfig';
import {} from './CSS/PackageDepositModal.css';
const { Title, Text } = Typography;

interface RechargePackage {
  id: string;
  name: string;
  price: number;
  plus: number;
}

interface DepositPackageModalProps {
  visible: boolean;
  onClose: () => void;
  onConfirm: (amount: number, plus: number) => void;
}

const iconMap: Record<string, JSX.Element> = {
  'Cơ bản': <CheckCircleTwoTone twoToneColor="#52c41a" />,
  Pro: <StarTwoTone twoToneColor="#1677ff" />,
  Ultra: <ThunderboltTwoTone twoToneColor="#fa541c" />,
  Mega: <CrownTwoTone twoToneColor="#722ed1" />,
};

const colorMap: Record<string, string> = {
  'Cơ bản': '#52c41a',
  Pro: '#1677ff',
  Ultra: '#fa541c',
  Mega: '#722ed1',
};

const gradientMap: Record<string, string> = {
  'Cơ bản': 'linear-gradient(135deg, #52c41a 0%, #73d13d 100%)',
  Pro: 'linear-gradient(135deg, #1677ff 0%, #40a9ff 100%)',
  Ultra: 'linear-gradient(135deg, #fa541c 0%, #ff7a45 100%)',
  Mega: 'linear-gradient(135deg, #722ed1 0%, #9254de 100%)',
};

const DepositPackageModal: React.FC<DepositPackageModalProps> = ({
  visible,
  onClose,
  onConfirm,
}) => {
  const [selectedPackage, setSelectedPackage] = useState<number | null>(null);
  const [packages, setPackages] = useState<RechargePackage[]>([]);
  const [loading, setLoading] = useState<boolean>(true);

  const fetchPackages = async () => {
    try {
      const res = await axiosInstance.get(
        '/admin/AdminSetting/recharge-packages'
      );
      if (res.data.statusCode === '200') {
        setPackages(res.data.data);
      } else {
        message.error('Tải gói nạp thất bại');
      }
    } catch (err) {
      console.error(err);
      message.error('Lỗi kết nối server');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    if (visible) {
      fetchPackages();
    }
  }, [visible]);

  return (
    <Modal
      style={{ marginTop: 20, marginBottom: 100 }}
      open={visible}
      onCancel={onClose}
      footer={null}
      centered
      width={1200}
      title={
        <div style={{ textAlign: 'center', padding: '16px 0' }}>
          <Title
            level={2}
            style={{
              background: 'linear-gradient(135deg, #667eea 0%, #764ba2 100%)',
              WebkitBackgroundClip: 'text',
              WebkitTextFillColor: 'transparent',
              fontWeight: 600,
            }}
          >
            Chọn gói nạp phù hợp
          </Title>
          <Text type="secondary" style={{ fontSize: 16 }}>
            Tận hưởng dịch vụ với giá cả hợp lý
          </Text>
        </div>
      }
      styles={{
        body: {
          background: 'linear-gradient(135deg, #f5f7fa 0%, #c3cfe2 100%)',
          borderRadius: 16,
          padding: '32px 24px',
        },
      }}
    >
      {loading ? (
        <Spin tip="Đang tải gói nạp..." />
      ) : (
        <Row gutter={[24, 24]} justify="center">
          {packages.map((pkg) => {
            const color = colorMap[pkg.name] || '#1677ff';
            const gradient =
              gradientMap[pkg.name] ||
              'linear-gradient(135deg, #1677ff 0%, #40a9ff 100%)';
            const icon = iconMap[pkg.name] || (
              <CheckCircleTwoTone twoToneColor={color} />
            );

            return (
              <Col xs={24} sm={12} md={12} lg={6} key={pkg.id}>
                <Card
                  style={{
                    height: 400,
                    borderRadius: 20,
                    boxShadow:
                      selectedPackage === pkg.price
                        ? `0 12px 28px rgba(0,0,0,0.15), 0 0 0 3px ${color}20`
                        : '0 8px 24px rgba(0,0,0,0.08)',
                    backgroundColor: '#fff',
                    textAlign: 'center',
                    border:
                      selectedPackage === pkg.price
                        ? `2px solid ${color}`
                        : '1px solid #f0f0f0',
                    transform:
                      selectedPackage === pkg.price
                        ? 'translateY(-4px)'
                        : 'translateY(0)',
                  }}
                >
                  {/* Header */}
                  <div
                    style={{
                      background: gradient,
                      padding: '24px 20px 20px',
                      borderRadius: '20px 20px 0 0',
                      marginBottom: 20,
                    }}
                  >
                    <div style={{ fontSize: '2em', marginBottom: 8 }}>
                      {icon}
                    </div>
                    <Title
                      level={4}
                      style={{ color: '#fff', margin: 0, fontWeight: 600 }}
                    >
                      {pkg.name}
                    </Title>
                  </div>

                  {/* Price */}
                  <div style={{ padding: '0 20px 20px', height: '46px' }}>
                    {pkg.plus === 0 && (
                      <>
                        <Title
                          level={2}
                          style={{
                            margin: 0,
                            color: '#1a1a1a',
                            fontWeight: 700,
                            display: 'flex',
                            alignItems: 'center',
                            justifyContent: 'center',
                          }}
                        >
                          {pkg.price.toLocaleString('vi-VN')}
                          <div
                            style={{
                              fontWeight: 600,
                              fontSize: '18px',
                              marginTop: '9px',
                            }}
                          >
                            &nbsp;VNĐ
                          </div>
                        </Title>
                        <Title
                          level={5}
                          style={{
                            color: '#1a1a1a',
                            fontWeight: 700,
                            height: 40,
                          }}
                        ></Title>
                      </>
                    )}

                    {pkg.plus != 0 && (
                      <>
                        <Title
                          level={2}
                          style={{
                            margin: 0,
                            color: '#1a1a1a',
                            fontWeight: 700,
                            display: 'flex',
                            alignItems: 'center',
                            justifyContent: 'center',
                          }}
                        >
                          {pkg.price.toLocaleString('vi-VN')}
                          <div
                            style={{
                              fontWeight: 600,
                              fontSize: '18px',
                              marginTop: '9px',
                            }}
                          >
                            &nbsp;VNĐ
                          </div>
                        </Title>
                        <Title
                          level={5}
                          style={{
                            color: '#1a1a1a',
                            fontWeight: 700,
                            height: 40,
                          }}
                        >
                          <span style={{ fontWeight: '500', color: 'green' }}>
                            +
                          </span>
                          <span style={{ fontWeight: '500', color: 'green' }}>
                            {pkg.plus.toLocaleString('vi-VN')}đ
                          </span>
                        </Title>
                      </>
                    )}
                    <Divider />

                    <Button
                      type="primary"
                      size="large"
                      block
                      onClick={() => {
                        setSelectedPackage(pkg.price);
                        onConfirm(pkg.price, pkg.plus);
                      }}
                      style={{
                        background:
                          selectedPackage === pkg.price ? gradient : color,
                        border: 'none',
                        borderRadius: 12,
                        height: 48,
                        fontSize: '1.1em',
                        fontWeight: 600,
                        transition: 'all 0.2s ease',
                        transform:
                          selectedPackage === pkg.price
                            ? 'scale(1.05)'
                            : 'scale(1)',
                        boxShadow:
                          selectedPackage === pkg.price
                            ? `0 4px 20px ${color}50`
                            : '0 2px 8px rgba(0,0,0,0.05)',
                      }}
                      onMouseEnter={(e) => {
                        e.currentTarget.style.transform = 'scale(1.05)';
                        e.currentTarget.style.boxShadow = `0 6px 24px ${color}50`;
                      }}
                      onMouseLeave={(e) => {
                        e.currentTarget.style.transform =
                          selectedPackage === pkg.price
                            ? 'scale(1.05)'
                            : 'scale(1)';
                        e.currentTarget.style.boxShadow =
                          selectedPackage === pkg.price
                            ? `0 4px 20px ${color}50`
                            : '0 2px 8px rgba(0,0,0,0.05)';
                      }}
                    >
                      {selectedPackage === pkg.price
                        ? '✓ Đã chọn'
                        : 'Chọn gói này'}
                    </Button>
                  </div>
                </Card>
              </Col>
            );
          })}
        </Row>
      )}

      {/* Footer info */}
      <div
        style={{
          textAlign: 'center',
          marginTop: 32,
          padding: '24px 0 16px',
          borderTop: '1px solid #e8e8e8',
        }}
      >
        <Text type="secondary" style={{ fontSize: '14px' }}>
          Thanh toán an toàn - Kích hoạt ngay lập tức
        </Text>
      </div>
    </Modal>
  );
};

export default DepositPackageModal;
