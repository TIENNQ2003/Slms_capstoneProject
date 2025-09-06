import React, { useEffect, useState } from 'react';
import { Card, Typography, Col, Row, Tooltip } from 'antd';
import {
  LikeOutlined,
  MessageOutlined,
  ShareAltOutlined,
} from '@ant-design/icons';
import { InteractionData } from '../../../types/statistic/interface/statistic.interface';
import axiosInstance from '../../../configs/AxiosConfig';
import SectionTitleWithNumber from '../MaterialComponent/SectionTitleWithNumber';
import PostInteractionByDatePieChart from '../PieChart/PostInractionByDate';
import './PostInteractionSummary.css';
import { useFilterContext } from '../MaterialComponent/StatisticFilterContext';

const interactionIconMap: Record<string, React.ReactNode> = {
  Reactions: <LikeOutlined />,
  Comments: <MessageOutlined />,
  Reshares: <ShareAltOutlined />,
};

const interactionGradientMap: Record<string, string> = {
  Reactions: '#6366F1',
  Comments: '#F59E0B',
  Reshares: '#10B981',
};

export default function PostInteractionSummary() {
  const [data, setData] = useState<InteractionData[]>([]);

  const { filter } = useFilterContext();

  const [totals, setTotals] = useState({
    Reactions: 0,
    Comments: 0,
    Reshares: 0,
  });

  const fetchData = async () => {
    try {
      const response = await axiosInstance.get(
        '/Statistics/post-interactions-by-date',
        {
          params: filter,
        }
      );

      const apiData: InteractionData[] = response.data.data;

      setData(apiData);

      const totalReactions = apiData.reduce(
        (sum, item) => sum + item.totalReactions,
        0
      );
      const totalComments = apiData.reduce(
        (sum, item) => sum + item.totalComments,
        0
      );
      const totalReshares = apiData.reduce(
        (sum, item) => sum + item.totalReshares,
        0
      );

      setTotals({
        Reactions: totalReactions,
        Comments: totalComments,
        Reshares: totalReshares,
      });
    } catch (error) {
      console.error('Error fetching post interaction data:', error);
    }
  };

  useEffect(() => {
    fetchData();
  }, [filter]);

  const grandTotal = totals.Reactions + totals.Comments + totals.Reshares;

  const renderItem = (label: string, value: number) => {
    const percent = grandTotal ? (value / grandTotal) * 100 : 0;
    const icon = interactionIconMap[label];
    const color = interactionGradientMap[label];

    const labelText =
      label === 'Reactions'
        ? 'Lượt Thích'
        : label === 'Comments'
          ? 'Bình luận'
          : 'Chia sẻ';

    return (
      <div key={label} style={{ marginBottom: 20 }}>
        <div
          style={{
            display: 'flex',
            justifyContent: 'space-between',
            alignItems: 'center',
            gap: 12,
            marginBottom: 6,
          }}
        >
          <div style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
            <span style={{ fontSize: 18, color: '#2c3e50' }}>{icon}</span>
            <Typography.Text strong style={{ fontSize: 13 }}>
              {labelText}
            </Typography.Text>
          </div>

          <Typography.Text style={{ fontSize: 12 }}>
            {value.toLocaleString()} ({percent.toFixed(1)}%)
          </Typography.Text>
        </div>

        <Tooltip title={`${value.toLocaleString()} (${percent.toFixed(1)}%)`}>
          <div
            className="interaction-bar"
            style={{
              backgroundColor: color,
              width: `${percent}%`,
            }}
          />
        </Tooltip>
      </div>
    );
  };

  return (
    <div>
      <SectionTitleWithNumber number={2} text="Độ lan tỏa" />

      <Row gutter={16} style={{ flexDirection: 'row' }}>
        <Col xs={24} sm={12}>
          <Card
            title="Ước tính số lượt tiếp cận nội dung"
            style={{
              borderRadius: 12,

              height: '100%',
            }}
          >
            {renderItem('Reactions', totals.Reactions)}
            {renderItem('Comments', totals.Comments)}
            {renderItem('Reshares', totals.Reshares)}
          </Card>
        </Col>

        <Col xs={24} sm={12}>
          <PostInteractionByDatePieChart />
        </Col>
      </Row>
    </div>
  );
}
