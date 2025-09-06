import { Card, Menu, Typography } from 'antd';
import {
  BarChartOutlined,
  PieChartOutlined,
  LineChartOutlined,
  CalendarOutlined,
} from '@ant-design/icons';
import './MenuItem.css';

const { Title } = Typography;

export default function MenuStatisticComponent() {
  const menuItems = [
    {
      key: 'platformSummary',
      icon: <BarChartOutlined />,
      label: 'Tin bài đề cập',
    },
    {
      key: 'pieChart',
      icon: <PieChartOutlined />,
      label: 'Sắc thái nội dung',
    },
    {
      key: 'spreadArticle',
      icon: <CalendarOutlined />,
      label: 'Độ lan tỏa bài viết',
    },
    {
      key: 'postsByDate',
      icon: <CalendarOutlined />,
      label: 'Nguồn đăng bài nổi bật',
    },
    {
      key: 'lineChart',
      icon: <LineChartOutlined />,
      label: 'Tin bài nổi bật',
    },
    {
      key: 'Topic',
      icon: <LineChartOutlined />,
      label: 'Chuyên đề',
    },
  ];

  return (
    <div
      style={{
        position: 'sticky',
        zIndex: 100,
        top: 90,
        maxHeight: 'calc(100vh - 100px)',
        overflowY: 'auto',
        boxShadow: '0 2px 8px rgba(0, 0, 0, 0.1)',
      }}
    >
      <Card>
        <Title level={5} style={{ marginBottom: 12 }}>
          📑 Mục lục
        </Title>
        <Menu mode="vertical" items={menuItems} style={{ border: 'none' }} />
      </Card>
    </div>
  );
}
