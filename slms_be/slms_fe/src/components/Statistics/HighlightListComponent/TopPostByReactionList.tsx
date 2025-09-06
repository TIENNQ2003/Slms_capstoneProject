import React from 'react';
import { List, Typography, Tag, Space, Card, Button, Spin } from 'antd';
import moment from 'moment';
import { useFilterContext } from '../MaterialComponent/StatisticFilterContext';
import { useTopPostsByReaction } from '../../../hooks/Statistic/SummaryReport/useTopPostByReaction';
import { Tooltip } from 'antd';
import './TopPostByReactionList.css';
const platformColorMap: Record<string, string> = {
  Youtube: '#FF0000',
  Facebook: '#1877F2',
  Tiktok: '#000000',
  Website: '#166fe5',
};

const platformTextColorMap: Record<string, string> = {
  Youtube: '#FFFFFF',
  Facebook: '#FFFFFF',
  Tiktok: '#FFFFFF',
  Website: '#FFFFFF',
};

const TopPostsByReactionList = () => {
  const { filter } = useFilterContext();
  const { data = [], isLoading, isError } = useTopPostsByReaction(filter);

  if (isLoading) return <Spin tip="Đang tải top bài viết..." />;
  if (isError) return <div>Đã xảy ra lỗi khi tải dữ liệu.</div>;

  return (
    <Card className='reaction-list-2003'
      title={
        <Typography.Title level={4} style={{ margin: 0 }}>
          Top bài viết theo lượt tương tác cảm xúc
        </Typography.Title>
      }
      headStyle={{
        borderBottom: '1px solid #f0f0f0',
        padding: '16px 24px',
      }}
      bodyStyle={{ padding: 0 }}
      style={{
        borderRadius: 8,
        boxShadow: '0 1px 2px 0 rgba(0,0,0,0.03)',
        border: '1px solid #f0f0f0',
      }}
    >
      <List
        pagination={{ pageSize: 4, style: { padding: '16px 24px' } }}
        dataSource={data}
        renderItem={(item, index) => (
          <List.Item
            key={index}
            style={{
              padding: '16px 24px',
              borderBottom: '1px solid #f0f0f0',
            }}
          >
            <div style={{ width: '100%' }}>
              {/* Header row */}
              <div
                style={{
                  justifyContent: 'space-between',
                  alignItems: 'flex-start',
                  marginBottom: 8,
                }}
              >
                <Tag
                  color={platformColorMap[item.postPlatform] || '#d9d9d9'}
                  style={{
                    color: platformTextColorMap[item.postPlatform] || '#000',
                    borderRadius: 4,
                    fontWeight: 500,
                    marginRight: 0,
                  }}
                >
                  {item.postPlatform}
                </Tag>

                <Typography.Text type="secondary" style={{ fontSize: 12 }}>
                  {moment(item.publishDate).format('DD/MM/YYYY HH:mm')}
                </Typography.Text>
              </div>

              {/* Title */}
              <Tooltip title={item.title}>
                <Typography.Text
                  strong
                  style={{
                    display: 'block',
                    fontSize: 15,
                    marginBottom: 8,
                    lineHeight: 1.4,
                  }}
                >
                  {`${index + 1}. ${item.title}`}
                </Typography.Text>
              </Tooltip>

              {/* Stats row */}
              <div
                style={{
                  display: 'flex',
                  gap: 16,
                  marginBottom: 12,
                }}
              >
                <Typography.Text type="secondary" style={{ fontSize: 13 }}>
                  <span style={{ fontWeight: 500, color: '#262626' }}>
                    {item.reactionCount.toLocaleString()}
                  </span>{' '}
                  lượt cảm xúc
                </Typography.Text>

                {item.commentCount > 0 && (
                  <Typography.Text type="secondary" style={{ fontSize: 13 }}>
                    <span style={{ fontWeight: 500, color: '#262626' }}>
                      {item.commentCount.toLocaleString()}
                    </span>{' '}
                    bình luận
                  </Typography.Text>
                )}
              </div>

              {/* Button */}
              {item.originUrl && (
                <div style={{ textAlign: 'right' }}>
                  <Button
                    type="link"
                    size="small"
                    href={item.originUrl}
                    target="_blank"
                    rel="noopener noreferrer"
                    style={{
                      padding: '0 8px',
                      fontSize: 13,
                      height: 'auto',
                    }}
                  >
                    Xem bài viết →
                  </Button>
                </div>
              )}
            </div>
          </List.Item>
        )}
      />
    </Card>
  );
};

export default TopPostsByReactionList;