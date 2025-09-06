import { Card, Col, Row, Table, Typography } from 'antd';
import { useEffect, useMemo, useState } from 'react';
import { LinkOutlined } from '@ant-design/icons';
import axiosInstance from '../../../configs/AxiosConfig';
import { useFilterContext } from '../MaterialComponent/StatisticFilterContext';

const { Text } = Typography;

export const TrendingOverview = () => {
  const [trendingData, setTrendingData] = useState({
    hashtags: [],
    links: [],
    sites: [],
  });

  const { filter } = useFilterContext();

  const fetchTrendingOverview = async () => {
    try {
      const cleanedFilter = Object.fromEntries(
        Object.entries(filter).filter(([_, v]) => v != null)
      );

      const res = await axiosInstance.get('/Statistics/trending-overview', {
        params: cleanedFilter,
      });

      setTrendingData(
        res.data?.data || {
          hashtags: [],
          links: [],
          sites: [],
        }
      );
    } catch (error) {
      console.error('Lỗi khi fetch trending-overview:', error);
    }
  };

  useEffect(() => {
    fetchTrendingOverview();
  }, [filter]);

  const getColumns = (type: 'hashtag' | 'links' | 'sites') => [
    {
      title:
        type === 'hashtag'
          ? 'Hashtag'
          : type === 'links'
            ? 'Đường dẫn'
            : 'Nguồn',
      dataIndex:
        type === 'hashtag' ? 'hashtag' : type === 'links' ? 'url' : 'host',
      key: 'name',
      render: (text: string) => {
        // Nếu text chưa có http:// hoặc https:// thì thêm https:// vào
        const url =
          text.startsWith('http://') || text.startsWith('https://')
            ? text
            : `https://${text}`;

        return (
          <a
            href={type === 'hashtag' ? undefined : url}
            target="_blank"
            rel="noopener noreferrer"
          >
            <Text strong>{text}</Text>
            {type !== 'hashtag' && <LinkOutlined style={{ marginLeft: 8 }} />}
          </a>
        );
      },
    },
    {
      title: 'Đề cập',
      dataIndex: 'count',
      key: 'count',
    },
  ];

  // Tối ưu: Dùng useMemo để tránh tạo lại cột mỗi lần render
  const hashtagColumns = useMemo(() => getColumns('hashtag'), []);
  const linkColumns = useMemo(() => getColumns('links'), []);
  const siteColumns = useMemo(() => getColumns('sites'), []);

  return (
    <Row gutter={16}>
      <Col span={7}>
        <Card title="Xu hướng hashtags">
          <Table
            dataSource={trendingData.hashtags}
            columns={hashtagColumns}
            rowKey={(record) => record.hashtag}
            size="small"
            pagination={{ pageSize: 5 }}
          />
        </Card>
      </Col>
      <Col span={11}>
        <Card title="Đường dẫn nổi bật">
          <Table
            dataSource={trendingData.links}
            columns={linkColumns}
            rowKey={(record) => record.url}
            size="small"
            pagination={{ pageSize: 5 }}
          />
        </Card>
      </Col>
      <Col span={6}>
        <Card title="Trang đề cập nhiều nhất">
          <Table
            dataSource={trendingData.sites}
            columns={siteColumns}
            rowKey={(record) => record.host}
            size="small"
            pagination={{ pageSize: 5 }}
          />
        </Card>
      </Col>
    </Row>
  );
};

export default TrendingOverview;
