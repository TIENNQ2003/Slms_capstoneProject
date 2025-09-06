import React, { useEffect, useState } from 'react';
import { Card, Typography, Tooltip } from 'antd';

import './CommentSentimentSummary.css';
import axiosInstance from '../../../../configs/AxiosConfig';
import { useFilterContext } from '../../MaterialComponent/StatisticFilterContext';
import { SentimentData } from '../../../../types/statistic/interface/statistic.interface';
import { FrownOutlined, MehOutlined, SmileOutlined } from '@ant-design/icons';

const sentimentConfig = {
  Positive: {
    label: 'Tích cực',
    icon: <SmileOutlined />,
    color: '#52c41a', // Xanh lá cây
  },
  Negative: {
    label: 'Tiêu cực',
    icon: <FrownOutlined />,
    color: '#ff4d4f', // Đỏ cảnh báo
  },
  Neutral: {
    label: 'Trung tính',
    icon: <MehOutlined />,
    color: '#8c8c8c', // Xám trung tính
  },
};

export default function CommentSentimentSummary() {
  const [data, setData] = useState<SentimentData[]>([]);
  const [total, setTotal] = useState<number>(0);
  const { filter } = useFilterContext();

  useEffect(() => {
    fetchData();
  }, [filter]);

  const fetchData = async () => {
    try {
      const response = await axiosInstance.get(
        '/Statistics/comment-sentiment',
        { params: filter }
      );
      const list: SentimentData[] = Array.isArray(response.data.data)
        ? response.data.data
        : [];
      setData(list);
      const totalCount = list.reduce(
        (sum, item) => sum + (item.totalComments || 0),
        0
      );
      setTotal(totalCount);
    } catch (error) {
      console.error('Lỗi khi lấy dữ liệu sentiment:', error);
    }
  };

  return (
    <Card
      title={
        <Typography.Title
          level={4}
          style={{ marginBottom: 0, color: '#2c3e50' }}
        >
          Diễn biến Sắc thái của bình luận
        </Typography.Title>
      }
      className="comment-sentiment-card"
    >
      {data.length === 0 ? (
        <Typography.Text type="secondary">Không có dữ liệu</Typography.Text>
      ) : (
        data.map((item) => {
          const { commentSentimentType, totalComments } = item;
          const config = sentimentConfig[commentSentimentType];
          const percent = total ? (totalComments / total) * 100 : 0;

          return (
            <div key={commentSentimentType} className="sentiment-bar-wrapper">
              <div className="sentiment-label">
                {config?.icon && (
                  <span className="sentiment-icon" style={{ color: '#2c3e50' }}>
                    {config.icon}
                  </span>
                )}
                <Typography.Text strong style={{ fontSize: 13 }}>
                  {config?.label || commentSentimentType}
                </Typography.Text>
              </div>
              <Tooltip
                title={`${totalComments.toLocaleString()} bình luận (${percent.toFixed(
                  1
                )}%)`}
              >
                <div className="sentiment-bar">
                  <div
                    className="sentiment-bar-fill"
                    style={{
                      width: `${percent}%`,
                      backgroundColor: config?.color,
                    }}
                  />
                </div>
              </Tooltip>
              <div className="sentiment-percent">
                <Typography.Text style={{ fontSize: 12 }}>
                  {percent.toFixed(1)}%
                </Typography.Text>
              </div>
            </div>
          );
        })
      )}
    </Card>
  );
}
