import React, { useEffect, useRef, useState } from 'react';
import { Typography } from 'antd';
import axiosInstance from '../../configs/AxiosConfig';
import './TiktokSection.css';
import { extractUsername, getRandomAvatar } from '../../helper/Post';
import TikTokVideoCard from './TiktokVideoCard';

const { Title, Paragraph } = Typography;

interface TikTokVideo {
  id: string;
  username: string;
  caption: string;
  likes: string;
  comments: string;
  shares: string;
  avatar: string;
  originUrlTiktok: string;
}

export const TikTokSection: React.FC = () => {
  const [videos, setVideos] = useState<TikTokVideo[]>([]);
  const [currentVideoIndex, setCurrentVideoIndex] = useState(0);
  const containerRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    const fetchTikTokPosts = async () => {
      try {
        const response = await axiosInstance.get(
          '/Posts/Free-Listing?pageIndex=1&pageSize=86&Platforms=1'
        );
        const items = response.data.items;

        const mappedVideos = items.map(
          (item: any): TikTokVideo => ({
            id: item.id,
            username: extractUsername(item.originUrl),
            caption: item.title || 'Video TikTok nổi bật',
            likes: item.reactionCount ?? 0,
            comments: item.commentCount ?? 0,
            shares: item.reshareCount ?? 0,
            avatar: getRandomAvatar(),
            originUrlTiktok: item.originUrl,
          })
        );

        setVideos(mappedVideos);
      } catch (error) {
        console.error('Lỗi khi tải video TikTok.', error);
      }
    };

    fetchTikTokPosts();
  }, []);

  useEffect(() => {
    if (videos.length === 0) return;

    const interval = setInterval(() => {
      setCurrentVideoIndex((prevIndex) => (prevIndex + 1) % videos.length);
    }, 30000);

    return () => clearInterval(interval);
  }, [videos]);

  useEffect(() => {
    if (containerRef.current) {
      const scrollPosition = currentVideoIndex * 100;
      containerRef.current.style.transform = `translateY(-${scrollPosition}%)`;
    }
  }, [currentVideoIndex]);

  if (videos.length === 0) return null;

  return (
    <div className="tiktok-section-container">
      <div className="tiktok-content-wrapper">
        {/* Left Side */}
        <div className="tiktok-info-column">
          <div className="tiktok-info-card">
            <Title level={4} className="tiktok-title">
              <span className="tiktok-icon">🎵</span>
              Xu Hướng Nổi Bật
            </Title>
            <Paragraph className="tiktok-description">
              Cập nhật nhanh chóng các hashtag và thử thách thịnh hành nhất trên
              TikTok Việt Nam.
            </Paragraph>
            <div className="trending-tags">
              <span className="tag">#viral</span>
              <span className="tag">#trending</span>
              <span className="tag">#vietnam</span>
            </div>
          </div>

          <div className="tiktok-info-card">
            <Title level={4} className="tiktok-title">
              <span className="tiktok-icon">🎬</span>
              Nội Dung Đa Dạng
            </Title>
            <Paragraph className="tiktok-description">
              Khám phá video từ nhiều lĩnh vực như giải trí, giáo dục, ẩm thực,
              du lịch và đời sống.
            </Paragraph>
            <div className="content-categories">
              <div className="category">🍜 Ẩm thực</div>
              <div className="category">🎭 Giải trí</div>
              <div className="category">📚 Giáo dục</div>
              <div className="category">✈️ Du lịch</div>
            </div>
          </div>
        </div>

        {/* Right Side */}
        <div className="tiktok-phone-container">
          <div className="phone-frame">
            <div className="phone-notch" />
            <div className="phone-screen">
              <div className="tiktok-header">
                <div className="header-tabs">
                  <span className="tab">Dành cho bạn</span>
                  <span className="tab active">Đang follow</span>
                </div>
              </div>

              <div className="videos-container" ref={containerRef}>
                {videos.map((video, index) => (
                  <TikTokVideoCard
                    key={video.id}
                    video={video}
                    isActive={index === currentVideoIndex}
                  />
                ))}
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};
