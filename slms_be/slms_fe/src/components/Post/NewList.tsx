import { Card, Col, Flex, Row, Typography, Checkbox, Tag } from 'antd';
import { GlobalOutlined } from '@ant-design/icons';
import { useState } from 'react';
import { getSentimentTagColor } from '../../helper/Topic';
import { NewsItem } from '../../modules/post/interface/ItemPost';

const { Title, Text } = Typography;

interface NewListProps {
  items: NewsItem[];
  viewMode: 'grid' | 'list';
}

export const NewList = ({ items, viewMode }: NewListProps) => {
  const [selectedIds, setSelectedIds] = useState<string[]>([]);

  const handleCheckboxChange = (id: string, checked: boolean) => {
    setSelectedIds((prev) =>
      checked ? [...prev, id] : prev.filter((itemId) => itemId !== id)
    );
  };

  if (viewMode === 'list') {
    return (
      <Flex vertical gap="middle">
        {items.map((item) => (
          <Card key={item.id}>
            <div style={{ position: 'relative' }}>
              <div
                style={{ position: 'absolute', top: 0, right: 0, padding: 8 }}
              >
                <Checkbox
                  checked={selectedIds.includes(item.id)}
                  onChange={(e) =>
                    handleCheckboxChange(item.id, e.target.checked)
                  }
                />
              </div>
              <Flex gap="small" align="start">
                <Flex vertical>
                  <Title level={5} style={{ marginBottom: 0 }}>
                    {item.title}
                  </Title>
                  <Text type="secondary" style={{ fontSize: 12 }}>
                    Đã đăng lúc {item.publishedAt} - {item.source}
                  </Text>
                  <Text>{item.description}</Text>
                </Flex>
              </Flex>
            </div>
          </Card>
        ))}
      </Flex>
    );
  }

  return (
    <Row gutter={[16, 16]}>
      {items.map((item) => (
        <Col xs={24} sm={12} md={8} key={item.id}>
          <Card
            hoverable
            cover={
              <div style={{ position: 'relative' }}>
                <img
                  alt={item.title}
                  src={item.image || '/images/placeholder.jpg'}
                  style={{ height: 150, objectFit: 'cover', width: '100%' }}
                />
                <div style={{ position: 'absolute', top: 8, right: 8 }}>
                  <Checkbox
                    checked={selectedIds.includes(item.id)}
                    onChange={(e) =>
                      handleCheckboxChange(item.id, e.target.checked)
                    }
                  />
                </div>
              </div>
            }
          >
            <Flex vertical gap="small">
              <Flex align="center" gap="small">
                <GlobalOutlined />
                <Text type="secondary" style={{ fontSize: 12 }}>
                  Đã đăng lúc {item.publishedAt} - {item.source}
                </Text>
              </Flex>
              <Title level={5} style={{ margin: 0 }}>
                {item.title}
              </Title>
              <Text>{item.description}</Text>
              <Flex justify="end" style={{ marginTop: 'auto' }}>
                <Tag color={getSentimentTagColor(item.sentimentType)}>
                  {item.sentimentType}
                </Tag>
              </Flex>
            </Flex>
          </Card>
        </Col>
      ))}
    </Row>
  );
};
