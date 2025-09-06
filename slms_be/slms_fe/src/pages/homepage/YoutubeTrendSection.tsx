import {
  ClockCircleOutlined,
  EyeOutlined,
  PlayCircleOutlined,
} from '@ant-design/icons';
import { Card, Col, Row, Typography } from 'antd';
import { AnimatePresence, motion } from 'framer-motion';
import { useEffect, useState } from 'react';
import './HomePage.css';
import axiosInstance from '../../configs/AxiosConfig';

const { Title, Paragraph } = Typography;

interface YoutubePost {
  id: string;
  title: string;
  viewCount: number;
  publishDate: string;
  originUrl: string;
}

export default function YoutubeTrendsSection() {
  const [youtubeVideos, setYoutubeVideos] = useState<YoutubePost[]>([]);
  const [activeIndex, setActiveIndex] = useState(0);

  useEffect(() => {
    const fetchYoutubePosts = async () => {
      try {
        const response = await axiosInstance.get(
          '/Posts/Free-Listing?pageIndex=1&pageSize=50&Platforms=2'
        );
        const items = response.data.items as YoutubePost[];

        // Map lại đúng định dạng cần
        const mappedVideos = items.map((item) => ({
          id: item.id,
          title: item.title,
          viewCount: item.viewCount,
          publishDate: item.publishDate,
          originUrl: item.originUrl,
        }));

        setYoutubeVideos(mappedVideos);
      } catch (error) {
        console.error('Lỗi khi fetch Youtube posts:', error);
      }
    };

    fetchYoutubePosts();
  }, []);

  // Auto slide video mỗi 4 giây
  useEffect(() => {
    if (youtubeVideos.length === 0) return;

    const interval = setInterval(() => {
      setActiveIndex((prev) => (prev + 1) % youtubeVideos.length);
    }, 8000);

    return () => clearInterval(interval);
  }, [youtubeVideos]);

  if (youtubeVideos.length === 0) return null;

  const video = youtubeVideos[activeIndex];

  // Hàm format view count
  const formatViews = (views: number) => {
    if (views >= 1000000) return `${(views / 1000000).toFixed(1)}M lượt xem`;
    if (views >= 1000) return `${(views / 1000).toFixed(1)}K lượt xem`;
    return `${views} lượt xem`;
  };

  // Hàm format date
  const formatDate = (dateString: string) => {
    const date = new Date(dateString);
    return date.toLocaleDateString('vi-VN');
  };

  return (
    <section>
      <div className="features-text">
        <Title
          className="features-text-title"
          style={{
            color: '#fff',
            fontFamily: 'Segoe UI, sans-serif',
          }}
          level={3}
        >
          Video Youtube nổi bật
        </Title>

        <Paragraph
          style={{
            color: 'black',
            fontSize: '17px',
            fontFamily: 'Segoe UI, sans-serif',
          }}
        >
          Cung cấp danh sách chi tiết bài đăng đã thu thập với mô tả, ngày và
          nguồn gốc rõ ràng.
        </Paragraph>
      </div>

      <Row gutter={32} align="middle">
        {/* LEFT SIDE */}
        {/* LEFT SIDE */}
        <Col xs={24} md={12}>
          <div
            style={{
              background: 'linear-gradient(135deg, #ff0000 0%, #cc0000 100%)',
              borderRadius: '16px',
              padding: '32px',
              color: 'white',
              position: 'relative',
              overflow: 'hidden',
              boxShadow: '0 10px 30px rgba(255, 0, 0, 0.3)',
            }}
          >
            {/* Background decoration */}
            <div
              style={{
                position: 'absolute',
                top: '-50px',
                right: '-50px',
                width: '150px',
                height: '150px',
                background: 'rgba(255, 255, 255, 0.1)',
                borderRadius: '50%',
                zIndex: 1,
              }}
            />
            <div
              style={{
                position: 'absolute',
                bottom: '-30px',
                left: '-30px',
                width: '100px',
                height: '100px',
                background: 'rgba(255, 255, 255, 0.08)',
                borderRadius: '50%',
                zIndex: 1,
              }}
            />

            {/* Content */}
            <div style={{ position: 'relative', zIndex: 2 }}>
              <Title
                level={3}
                style={{
                  color: 'white',
                  fontSize: '2.4rem',
                  fontWeight: 700,
                  marginBottom: '16px',
                  textShadow: '0 2px 4px rgba(0,0,0,0.3)',
                }}
              >
                🔥 Video Thịnh Hành
              </Title>

              <Paragraph
                style={{
                  color: 'rgba(255, 255, 255, 0.9)',
                  fontSize: '1.1rem',
                  lineHeight: '1.6',
                  marginBottom: '24px',
                  textShadow: '0 1px 2px rgba(0,0,0,0.2)',
                }}
              >
                Xem các video đang được quan tâm nhất trên YouTube, từ tin tức
                đến giải trí.
              </Paragraph>

              <div style={{ position: 'relative' }}>
                {[
                  { icon: '🎬', text: 'Video tự động phát và di chuyển.' },
                  {
                    icon: '🎯',
                    text: 'Chất lượng hình ảnh và âm thanh tối ưu.',
                  },
                  { icon: '💡', text: 'Gợi ý nội dung liên quan.' },
                ].map((item, index) => (
                  <div
                    key={index}
                    style={{
                      display: 'flex',
                      alignItems: 'center',
                      gap: '12px',
                      marginBottom: '12px',
                      padding: '8px 0',
                      borderLeft: '3px solid rgba(255, 255, 255, 0.4)',
                      paddingLeft: '16px',
                      transition: 'all 0.3s ease',
                    }}
                    onMouseEnter={(e) => {
                      e.currentTarget.style.borderLeftColor = 'white';
                      e.currentTarget.style.paddingLeft = '20px';
                    }}
                    onMouseLeave={(e) => {
                      e.currentTarget.style.borderLeftColor =
                        'rgba(255, 255, 255, 0.4)';
                      e.currentTarget.style.paddingLeft = '16px';
                    }}
                  >
                    <span style={{ fontSize: '1.2rem' }}>{item.icon}</span>
                    <span
                      style={{
                        color: 'rgba(255, 255, 255, 0.95)',
                        fontSize: '1rem',
                        fontWeight: 400,
                      }}
                    >
                      {item.text}
                    </span>
                  </div>
                ))}
              </div>
            </div>
          </div>
        </Col>

        {/* RIGHT SIDE */}
        <Col xs={24} md={12}>
          <AnimatePresence mode="wait">
            <motion.div
              key={video.id}
              initial={{ opacity: 0, x: 50 }}
              animate={{ opacity: 1, x: 0 }}
              exit={{ opacity: 0, x: -50 }}
              transition={{ duration: 0.5 }}
            >
              <Card
                hoverable
                cover={
                  <iframe
                    width="100%"
                    height="200"
                    src={`https://www.youtube.com/embed/${
                      video.originUrl.split('v=')[1]
                    }`}
                    title={video.title}
                    frameBorder="0"
                    allowFullScreen
                  ></iframe>
                }
                style={{ borderRadius: 12, overflow: 'hidden' }}
                bodyStyle={{ padding: '16px' }}
              >
                {/* Video Title */}
                <div
                  style={{
                    color: 'var(--yt-spec-text-primary, #0f0f0f)',
                    fontFamily: '"Roboto", "Arial", sans-serif',
                    fontSize: '1.6rem',
                    lineHeight: '2.2rem',
                    fontWeight: 500,
                    whiteSpace: 'normal',
                    wordWrap: 'break-word',
                    wordBreak: 'break-word',
                    marginBottom: '12px',
                  }}
                >
                  {video.title}
                </div>

                {/* Video Metadata */}
                <div
                  style={{
                    display: 'flex',
                    alignItems: 'center',
                    justifyContent: 'space-between',
                    flexWrap: 'wrap',
                    gap: '12px',
                    background:
                      'linear-gradient(135deg, #f8f9fa 0%, #e9ecef 100%)',
                    padding: '12px 16px',
                    borderRadius: '8px',
                    border: '1px solid #dee2e6',
                    boxShadow: '0 2px 4px rgba(0,0,0,0.05)',
                  }}
                >
                  {/* Views */}
                  <div
                    style={{
                      display: 'flex',
                      alignItems: 'center',
                      gap: '6px',
                      color: '#606060',
                      fontSize: '13px',
                      fontWeight: 400,
                    }}
                  >
                    <EyeOutlined
                      style={{
                        color: '#ff4444',
                        fontSize: '14px',
                      }}
                    />
                    <span>{formatViews(video.viewCount)}</span>
                  </div>

                  {/* Publish Date */}
                  <div
                    style={{
                      display: 'flex',
                      alignItems: 'center',
                      gap: '6px',
                      color: '#606060',
                      fontSize: '13px',
                      fontWeight: 400,
                    }}
                  >
                    <ClockCircleOutlined
                      style={{
                        color: '#1890ff',
                        fontSize: '14px',
                      }}
                    />
                    <span>{formatDate(video.publishDate)}</span>
                  </div>

                  {/* Watch Original */}
                  <a
                    href={video.originUrl}
                    target="_blank"
                    rel="noopener noreferrer"
                    style={{
                      display: 'flex',
                      alignItems: 'center',
                      gap: '6px',
                      color: '#ff0000',
                      textDecoration: 'none',
                      fontSize: '13px',
                      fontWeight: 500,
                      padding: '4px 8px',
                      borderRadius: '4px',
                      background: 'rgba(255, 0, 0, 0.08)',
                      border: '1px solid rgba(255, 0, 0, 0.2)',
                      transition: 'all 0.2s ease',
                    }}
                    onMouseEnter={(e) => {
                      e.currentTarget.style.background =
                        'rgba(255, 0, 0, 0.15)';
                      e.currentTarget.style.transform = 'translateY(-1px)';
                      e.currentTarget.style.boxShadow =
                        '0 4px 8px rgba(255, 0, 0, 0.2)';
                    }}
                    onMouseLeave={(e) => {
                      e.currentTarget.style.background =
                        'rgba(255, 0, 0, 0.08)';
                      e.currentTarget.style.transform = 'translateY(0)';
                      e.currentTarget.style.boxShadow = 'none';
                    }}
                  >
                    <PlayCircleOutlined style={{ fontSize: '14px' }} />
                    <span>Xem gốc</span>
                  </a>
                </div>
              </Card>
            </motion.div>
          </AnimatePresence>
        </Col>
      </Row>
    </section>
  );
}
