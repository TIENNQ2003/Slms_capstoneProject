import React, { useEffect, useState } from 'react';
import { List, Card, Typography, Space, Button, Pagination } from 'antd';
import axiosInstance from '../../../configs/AxiosConfig';
import { useFilterContext } from '../MaterialComponent/StatisticFilterContext';

const { Text } = Typography;

interface MentionItem {
  title: string;
  content: string;
  objectName: string;
  postPlatform: string;
  reactionCount: number;
  originUrl: string;
  publishDate: string;
  commentCount: number;
  sentimentType: number;
  viewCount: number;
  reactionDetail?: string;
}

const truncateTitle = (title: string, wordLimit = 4): string => {
  const words = title.trim().split(/\s+/);
  return words.length <= wordLimit
    ? title
    : words.slice(0, wordLimit).join(' ') + '...';
};

const truncateContent = (content: string, wordLimit: number): string => {
  const words = content.trim().split(/\s+/);
  return words.length <= wordLimit
    ? content
    : words.slice(0, wordLimit).join(' ') + '...';
};

const MentionList = () => {
  const [data, setData] = useState<MentionItem[]>([]);
  const [currentPage, setCurrentPage] = useState<number>(1);
  const [pageSize] = useState<number>(5); // tùy chỉnh số item mỗi trang
  const { filter } = useFilterContext();
  const [expandedItems, setExpandedItems] = useState<Set<number>>(new Set());

  useEffect(() => {
    const fetchData = async () => {
      try {
        const res = await axiosInstance.get(
          '/Statistics/top-posts-by-reaction',
          {
            params: filter,
          }
        );

        if (res.data?.statusCode === '200') {
          setData(res.data.data || []);
        }
      } catch (error) {
        console.error('Lỗi khi fetch mention data:', error);
      }
    };

    fetchData();
  }, [filter]);

  const toggleExpand = (index: number) => {
    setExpandedItems((prev) => {
      const newSet = new Set(prev);
      newSet.has(index) ? newSet.delete(index) : newSet.add(index);
      return newSet;
    });
  };

  const paginatedData = data.slice(
    (currentPage - 1) * pageSize,
    currentPage * pageSize
  );

  return (
    <Card
      title="Các bài đăng phổ biến"
      style={{
        height: 500,
        display: 'flex',
        flexDirection: 'column',
        overflow: 'hidden',
      }}
      bodyStyle={{
        padding: 0,
        flex: 1,
        display: 'flex',
        flexDirection: 'column',
        overflow: 'hidden',
      }}
    >
      <div style={{ flex: 1, overflowY: 'auto', padding: 12 }}>
        <List
          dataSource={paginatedData}
          split={false}
          pagination={false}
          renderItem={(item, index) => {
            const globalIndex = (currentPage - 1) * pageSize + index;
            const isExpanded = expandedItems.has(globalIndex);
            const wordCount = item.content?.trim().split(/\s+/).length || 0;

            return (
              <List.Item style={{ paddingBottom: 12 }}>
                <Card
                  size="small"
                  bodyStyle={{ padding: 16 }}
                  style={{
                    width: '100%',
                    boxShadow: '0 1px 3px rgba(0,0,0,0.06)',
                    borderRadius: 10,
                  }}
                >
                  <Space align="start" style={{ width: '100%' }}>
                    <a
                      href={item.originUrl}
                      target="_blank"
                      rel="noopener noreferrer"
                    >
                      <img
                        src={`https://ui-avatars.com/api/?name=${encodeURIComponent(
                          item.objectName
                        )}&background=random`}
                        alt="Avatar"
                        style={{
                          width: 48,
                          height: 48,
                          borderRadius: '50%',
                          objectFit: 'cover',
                        }}
                      />
                    </a>

                    <Space
                      direction="vertical"
                      style={{ flex: 1, minWidth: 0 }}
                    >
                      <div
                        style={{
                          display: 'flex',
                          alignItems: 'center',
                          width: '100%',
                        }}
                      >
                        <Space align="center" style={{ flex: 1, minWidth: 0 }}>
                          <img
                            src={
                              item.postPlatform.toLowerCase() === 'youtube'
                                ? 'https://app.brand24.com/static/img/icons/favs/youtube.com.ico.png'
                                : item.postPlatform.toLowerCase() === 'tiktok'
                                  ? 'https://cdn-icons-png.flaticon.com/512/3046/3046121.png'
                                  : 'https://cdn-icons-png.flaticon.com/512/16/16363.png'
                            }
                            alt="Platform icon"
                            style={{ width: 16, height: 16, flexShrink: 0 }}
                          />
                          <Text
                            strong
                            style={{
                              flex: 1,
                              minWidth: 0,
                              whiteSpace: 'nowrap',
                              overflow: 'hidden',
                              textOverflow: 'ellipsis',
                            }}
                          >
                            {truncateTitle(item.title)}
                          </Text>
                        </Space>

                        <Text
                          type="secondary"
                          style={{
                            background:
                              item.sentimentType === 1
                                ? '#e6fffb'
                                : item.sentimentType === 2
                                  ? '#fff1f0'
                                  : '#f4f4f4',
                            color:
                              item.sentimentType === 1
                                ? '#52c41a'
                                : item.sentimentType === 2
                                  ? '#ff4d4f'
                                  : '#7b8fa2',
                            fontWeight: 500,
                            borderRadius: 96,
                            paddingInline: 12,
                            whiteSpace: 'nowrap',
                            flexShrink: 0,
                            marginLeft: 8,
                            fontSize: 12,
                          }}
                        >
                          {item.sentimentType === 1
                            ? 'Tích cực'
                            : item.sentimentType === 2
                              ? 'Tiêu cực'
                              : 'Trung lập'}
                        </Text>
                      </div>

                      <Space size="middle" wrap>
                        <Text style={{ fontWeight: 500 }}>
                          {item.reactionCount} lượt cảm xúc
                        </Text>
                        <Text style={{ fontWeight: 500 }}>
                          {item.commentCount} bình luận
                        </Text>
                        <Text type="secondary" style={{ fontWeight: 500 }}>
                          Ngày đăng bài:{' '}
                          {new Date(item.publishDate).toLocaleDateString(
                            'vi-VN'
                          )}
                        </Text>
                      </Space>

                      <div>
                        <Text>
                          {isExpanded || wordCount <= 50
                            ? item.content
                            : truncateContent(item.content, 50)}
                        </Text>
                        {wordCount > 50 && (
                          <div>
                            <Button
                              type="link"
                              onClick={() => toggleExpand(globalIndex)}
                              style={{ padding: 0 }}
                            >
                              {isExpanded ? 'Ẩn bớt' : 'Xem thêm'}
                            </Button>
                          </div>
                        )}
                      </div>
                    </Space>
                  </Space>
                </Card>
              </List.Item>
            );
          }}
        />
      </div>

      {/* Phân trang */}
      <div
        style={{
          padding: 8,
          borderTop: '1px solid #f0f0f0',
          textAlign: 'right',
        }}
      >
        <Pagination
          current={currentPage}
          pageSize={pageSize}
          total={data.length}
          onChange={(page) => setCurrentPage(page)}
          showSizeChanger={false}
        />
      </div>
    </Card>
  );
};

export default MentionList;
