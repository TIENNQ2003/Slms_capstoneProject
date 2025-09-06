import { Avatar, Button, Col, Row, Space, Tag, Typography } from 'antd';
import { DeleteOutlined, StarFilled, StarOutlined } from '@ant-design/icons';
import { LinkedCard } from '../../types/wallet/interface/wallet.interface';
import './General.css';

const { Text } = Typography;

interface Props {
  card: LinkedCard;
  onSetDefault: (cardId: number) => void;
  onRemove: (cardId: number) => void;
}

export const LinkedCardItem: React.FC<Props> = ({
  card,
  onSetDefault,
  onRemove,
}) => (
  <div className="linked-card-item">
    <Row align="middle" justify="space-between">
      <Col flex="auto">
        <Space>
          <Avatar icon="🏦" />
          <Space direction="vertical" size={0}>
            <Text strong>{card.bankName}</Text>
            <Text type="secondary">{card.cardNumber}</Text>
          </Space>
        </Space>
      </Col>
      <Col>
        <Space>
          {card.isDefault ? (
            <Tag color="green" icon={<StarFilled />}>
              Mặc định
            </Tag>
          ) : (
            <Button
              type="link"
              icon={<StarOutlined />}
              onClick={() => onSetDefault(card.id)}
            >
              Đặt mặc định
            </Button>
          )}
          <Button
            type="link"
            danger
            icon={<DeleteOutlined />}
            onClick={() => onRemove(card.id)}
          >
            Xóa
          </Button>
        </Space>
      </Col>
    </Row>
  </div>
);
