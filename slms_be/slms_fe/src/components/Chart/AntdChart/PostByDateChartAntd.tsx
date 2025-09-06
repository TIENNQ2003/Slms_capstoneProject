import { Card } from 'antd';
import { Column } from '@ant-design/charts';
import dayjs from 'dayjs';

type Platform = 'Facebook' | 'Tiktok' | 'Youtube' | 'Website';

interface PostByDateItem {
  date: string;
  platforms: { platform: Platform; postCount: number }[];
}

interface Props {
  data: PostByDateItem[];
}

const transformData = (raw: PostByDateItem[]) => {
  const result: { date: string; platform: string; value: number }[] = [];
  raw.forEach((item) => {
    item.platforms.forEach((p) => {
      result.push({
        date: dayjs(item.date).format('DD/MM'),
        platform: p.platform,
        value: p.postCount,
      });
    });
  });
  return result;
};

export const PostsByDateChartAntd = ({ data }: Props) => {
  const chartData = transformData(data);

  const config = {
    data: chartData,
    isStack: true,
    xField: 'date',
    yField: 'value',
    seriesField: 'platform',
    height: 350,
    color: ({ platform }: { platform: string }) => {
      switch (platform) {
        case 'Facebook':
          return '#1877F2';
        case 'Tiktok':
          return '#000000';
        case 'Youtube':
          return '#FF0000';
        case 'Website':
          return '#00B96B';
        default:
          return '#d9d9d9';
      }
    },
    legend: {
      position: 'top',
    },
    tooltip: {
      shared: true,
      showMarkers: false,
    },
    interactions: [{ type: 'active-region' }],
  };

  return (
    <Card title="Thống kê bài viết theo ngày và nền tảng">
      <Column {...config} />
    </Card>
  );
};
