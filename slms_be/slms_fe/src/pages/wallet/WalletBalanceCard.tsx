import { Card, Row, Col, Avatar, Button, Typography, Space } from 'antd';
import { WalletOutlined, PlusOutlined } from '@ant-design/icons';
import { WalletInfo } from '../../types/wallet/interface/wallet.interface';
import './General.css';

const { Text, Title } = Typography;

interface WalletBalanceCardProps extends WalletInfo {
  onDeposit: () => void;
}

export const WalletBalanceCard: React.FC<WalletBalanceCardProps> = ({
  balance,
  onDeposit,
}) => {
  return (
    <Card className="balance-card">
      <Row align="middle" gutter={16}>
        <Col>
          <Avatar
            size={64}
            icon={<WalletOutlined />}
            className="balance-avatar"
          />
        </Col>
        <Col flex="auto">
          <Space direction="vertical" size={0}>
            <Text type="secondary">Số dư khả dụng</Text>
            <Title level={2} className="balance-amount">
              {balance.toLocaleString('vi-VN')} VNĐ
            </Title>
          </Space>
        </Col>
        <Col>
          <Button
            type="primary"
            size="large"
            icon={<PlusOutlined />}
            className="deposit-btn"
            onClick={onDeposit}
          >
            Nạp tiền
          </Button>
        </Col>
      </Row>
    </Card>
  );
};
