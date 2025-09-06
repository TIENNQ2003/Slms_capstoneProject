import React, { useEffect, useState } from 'react';
import { message, Typography } from 'antd';
import './HomePage.css';

import YoutubeTrendsSection from './YoutubeTrendSection';
import { TikTokSection } from './TiktokTrendSection';
import axiosInstance from '../../configs/AxiosConfig';
import { SectionWrapper } from './SectionWrapper';

import { HeaderBar } from './HeaderBar';
import DataAnalyticsCard from './Section/DataAnalyticsCard';
import CustomCard from './Section/CustomCard';
import Footer from './Footer';
import { useNavigate } from 'react-router-dom';
import { PostListNoAuth } from '../../components/Post/PostListNoAuth';

const { Title, Paragraph } = Typography;

export const HomePage = () => {
  const [viewMode, setViewMode] = useState<'grid' | 'list'>('grid');

  const { navigate } = useNavigate();

  const [loading, setLoading] = useState<boolean>(false);

  const [posts, setPosts] = useState<any[]>([]);

  const fetchPost = async () => {
    setLoading(true);
    try {
      const response = await axiosInstance.get('/Posts/Free-Listing');

      setPosts(response.data.items || []);
    } catch (error) {
      console.error('Fetch post failed', error);
      message.error('Lỗi khi lấy dữ liệu các bài đăng cho người dùng');
    }
  };

  useEffect(() => {
    fetchPost();
  }, []);

  return (
    <div className="homepage">
      <HeaderBar />

      <div>
        <SectionWrapper
          className="hero hero-background"
          title="Lắng nghe mạng xã hội: Hiểu rõ hơn về khách hàng của bạn"
          description="Khám phá sức mạnh của việc lắng nghe mạng xã hội để đưa ra các quyết định kinh doanh thông minh và hiệu quả hơn."
          titleLevel={2} // Hero thường là Title lớn nhất
        ></SectionWrapper>
      </div>

      {/* Section: Facebook Feed */}

      <section>
        <DataAnalyticsCard />
      </section>

      <section>
        <CustomCard />
      </section>

      {/* Section: YouTube Videos */}
      <section className="section section-youtube">
        <YoutubeTrendsSection />
      </section>

      {/* Section: TikTok Trends */}
      <section className="section section-tiktok">
        <div className="features-text">
          <Title
            className="features-text-title"
            style={{
              color: '#fff',
              fontFamily: 'Segoe UI, sans-serif',
            }}
            level={3}
          >
            Khám phá xu hướng TikTok
          </Title>
          <Paragraph
            style={{
              color: 'black',
              fontSize: '17px',
              fontFamily: 'Segoe UI, sans-serif',
            }}
          >
            Theo dõi hashtag, video ngắn và nội dung đa dạng với trải nghiệm
            cuộn liền mạch.
          </Paragraph>
        </div>

        <TikTokSection />
      </section>

      {/* Section: Collected Posts */}
      <section className="section">
        <div className="features-text">
          <Title
            className="features-text-title"
            style={{
              color: '#fff',
              fontFamily: 'Segoe UI, sans-serif',
            }}
            level={3}
          >
            Dữ liệu bài đăng đã thu thập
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

        <PostListNoAuth items={posts} setItems={setPosts} viewMode={viewMode} />
      </section>

      <footer>
        <Footer />
      </footer>
    </div>
  );
};
