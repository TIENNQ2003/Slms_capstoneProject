import {
  HeartOutlined,
  MessageOutlined,
  ShareAltOutlined,
} from '@ant-design/icons';
import { useEffect, useState } from 'react';
import { TikTokEmbed } from 'react-social-media-embed';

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

interface Props {
  video: TikTokVideo;
  isActive: boolean;
}

const TikTokVideoCard: React.FC<Props> = ({ video, isActive }) => {
  const [isClient, setIsClient] = useState(false);

  const isLocalHost = window.location.hostname === 'localhost';

  useEffect(() => {
    setIsClient(true);
  }, []);

  return (
    <div className={`tiktok-video-card ${isActive ? 'active' : ''}`}>
      <div className="video-preview">
        {!isLocalHost && isClient && video.originUrlTiktok ? (
          <TikTokEmbed url={video.originUrlTiktok} width="100%" height={570} />
        ) : (
          <div>Đang tải video...</div>
        )}
      </div>

      <div className="video-overlay">
        <div className="video-actions">
          <div className="action-item">
            <div className="action-button">
              <img src={video.avatar} alt="avatar" className="user-avatar" />
            </div>
            <span className="follow-btn">+</span>
          </div>

          <div className="action-item">
            <div className="action-button">
              <HeartOutlined />
            </div>
            <span className="action-count">{video.likes}</span>
          </div>

          <div className="action-item">
            <div className="action-button">
              <MessageOutlined />
            </div>
            <span className="action-count">{video.comments}</span>
          </div>

          <div className="action-item">
            <div className="action-button">
              <ShareAltOutlined />
            </div>
            <span className="action-count">{video.shares}</span>
          </div>

          <div className="action-item">
            <div className="action-button music-disc">
              <span>♪</span>
            </div>
          </div>
        </div>

        <div className="video-info">
          <div className="username">{video.username}</div>
          <div className="caption">{video.caption}</div>
        </div>
      </div>
    </div>
  );
};

export default TikTokVideoCard;
