import React, { useEffect, useState } from 'react';
import { Spin, Empty, Typography, Card, Tag } from 'antd';
import { FileTextOutlined, CalendarOutlined } from '@ant-design/icons';
import axiosInstance from '../../configs/AxiosConfig';

const API_URL = `${import.meta.env.VITE_API_SECRET}`;

interface Post {
  id: string;
  title?: string;
  content: string;
  url?: string;
  publishDate?: string;
  author?: string;
  source?: string;
}

interface CommentsProps {
  postId: string;
}

const CommentWebsites: React.FC<CommentsProps> = ({ postId }) => {
  const [post, setPost] = useState<Post | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchPost = async () => {
    setLoading(true);
    setError(null);
    try {
      const res = await axiosInstance.get(`${API_URL}/api/posts/getPostById/${postId}`);

      if (res.data && res.data.data) {
        setPost(res.data.data);
      } else {
        setError('Không tìm thấy dữ liệu bài viết');
      }
    } catch (err: any) {
      console.error('Lỗi khi lấy bài viết:', err);
      setError(
        err.response?.data?.message ||
        'Đã xảy ra lỗi khi tải dữ liệu. Vui lòng thử lại.'
      );
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    if (postId) {
      fetchPost();
    }
  }, [postId]);

  // Loading state
  if (loading) {
    return (
      <div style={{
        height: 500,
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'center'
      }}>
        <Spin size="large" />
      </div>
    );
  }

  // Error state
  if (error) {
    return (
      <div style={{ height: 500, display: 'flex', alignItems: 'center' }}>
        <Empty
          description={error}
          image={Empty.PRESENTED_IMAGE_SIMPLE}
        />
      </div>
    );
  }

  // No data state
  if (!post) {
    return (
      <div style={{ height: 500, display: 'flex', alignItems: 'center' }}>
        <Empty
          description="Không có dữ liệu bài viết"
          image={Empty.PRESENTED_IMAGE_SIMPLE}
        />
      </div>
    );
  }

  // No content state
  if (!post.content?.trim()) {
    return (
      <div style={{ height: 500, display: 'flex', alignItems: 'center' }}>
        <Empty
          description="Bài viết không có nội dung"
          image={Empty.PRESENTED_IMAGE_SIMPLE}
        />
      </div>
    );
  }

  return (
    <div style={{ height: 500, overflow: 'hidden', display: 'flex', flexDirection: 'column' }}>
      {/* Header Section */}
      <div
        style={{
          position: 'sticky',
          top: 0,
          background: 'white',
          zIndex: 10,
          padding: '12px 0',
          borderBottom: '1px solid #f0f0f0',
          marginBottom: 16,
        }}
      >
        {/* Warning Notice */}
        <Typography.Paragraph
          className="ai-warning-text"
          style={{ marginTop: 16 }}
        >
          ⚠️ Phân tích của AI có thể gây nhầm lẫn và không hoàn toàn chính xác.
          Hãy kiểm tra thông tin thật kỹ!
        </Typography.Paragraph>

        {/* Post Meta Information */}
        <div style={{ display: 'flex', alignItems: 'center', gap: 12, flexWrap: 'wrap' }}>
          <div style={{ display: 'flex', alignItems: 'center', gap: 6 }}>
            <FileTextOutlined style={{ color: '#1890ff' }} />
            <Typography.Text strong>Nội dung Website</Typography.Text>
          </div>

          {post.publishDate && (
            <div style={{ display: 'flex', alignItems: 'center', gap: 4 }}>
              <CalendarOutlined style={{ fontSize: 12, color: '#8c8c8c' }} />
              <Typography.Text type="secondary" style={{ fontSize: 12 }}>
                {new Date(post.publishDate).toLocaleString('vi-VN')}
              </Typography.Text>
            </div>
          )}

          {post.source && (
            <Tag color="blue" style={{ fontSize: 11 }}>
              {post.source}
            </Tag>
          )}
        </div>
      </div>

      {/* Content Section */}
      <div style={{
        flex: 1,
        overflow: 'auto',
        paddingRight: 8,
        paddingLeft: 4,
      }}>
        {/* Title if available */}
        {post.title && (
          <Typography.Title
            level={4}
            style={{
              marginBottom: 16,
              color: '#262626',
              lineHeight: 1.4
            }}
          >
            {post.title}
          </Typography.Title>
        )}

        {/* Main Content */}
        <Card
          bodyStyle={{
            padding: 16,
            backgroundColor: '#fafafa'
          }}
        >
          <Typography.Paragraph
            style={{
              whiteSpace: 'pre-wrap',
              lineHeight: 1.6,
              fontSize: 14,
              margin: 0,
              color: '#434343'
            }}
          >
            {post.content}
          </Typography.Paragraph>
        </Card>

        {/* Source URL if available */}
        {post.url && (
          <div style={{ marginTop: 12, padding: '8px 0' }}>
            <Typography.Text type="secondary" style={{ fontSize: 12 }}>
              <strong>Nguồn:</strong>{' '}
              <a
                href={post.url}
                target="_blank"
                rel="noopener noreferrer"
                style={{ wordBreak: 'break-all' }}
              >
                {post.url}
              </a>
            </Typography.Text>
          </div>
        )}
      </div>
    </div>
  );
};

export default CommentWebsites;