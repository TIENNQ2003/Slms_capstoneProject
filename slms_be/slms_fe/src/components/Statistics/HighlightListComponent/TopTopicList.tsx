import { Table, Typography, Progress, Card } from 'antd';
import { useEffect, useState } from 'react';
import axiosInstance from '../../../configs/AxiosConfig';
import { TopicData } from '../../../types/topic/interface/topic.interface';
import { useFilterContext } from '../MaterialComponent/StatisticFilterContext';

export default function TopTopicsByInteractionTable() {
  const [data, setData] = useState<TopicData[]>([]);
  const [totalAllInteraction, setTotalAllInteraction] = useState<number>(0);

  const { filter } = useFilterContext();

  useEffect(() => {
    axiosInstance
      .get('/Statistics/top-topics-by-interaction', {
        params: filter,
      })
      .then((res) => {
        const apiData = res.data.data as TopicData[];

        const totalInteraction = apiData.reduce(
          (sum, item) => sum + item.totalInteraction,
          0
        );

        setData(apiData);
        setTotalAllInteraction(totalInteraction);
      })
      .catch((err) => console.error('API Error:', err));
  }, [filter]);

  const columns = [
    {
      title: 'STT',
      dataIndex: 'index',
      key: 'index',
      render: (_: any, __: any, index: number) => index + 1,
      width: 60,
    },
    {
      title: 'Chuyên đề',
      dataIndex: 'topicName',
      key: 'topicName',
      render: (text: string) => (
        <Typography.Text strong>{text}</Typography.Text>
      ),
    },
    {
      title: 'Thích',
      dataIndex: 'reactionCount',
      key: 'reactionCount',
      render: (count: number) => count.toLocaleString(),
    },
    {
      title: 'Bình luận',
      dataIndex: 'commentCount',
      key: 'commentCount',
      render: (count: number) => count.toLocaleString(),
    },
    {
      title: 'Chia sẻ',
      dataIndex: 'reshareCount',
      key: 'reshareCount',
      render: (count: number) => count.toLocaleString(),
    },
    {
      title: 'Lượt tương tác & Tỷ lệ',
      key: 'interactionAndRate',
      render: (_: any, record: TopicData) => {
        const percent = totalAllInteraction
          ? (record.totalInteraction / totalAllInteraction) * 100
          : 0;
        return (
          <>
            <Typography.Text strong>
              {record.totalInteraction.toLocaleString()} ({percent.toFixed(2)}%)
            </Typography.Text>
            <Progress
              percent={parseFloat(percent.toFixed(2))}
              size="small"
              strokeColor="#1890ff"
              showInfo={false}
            />
          </>
        );
      },
    },
  ];

  return (
    <div>
      {/* <SectionTitleWithNumber number={7} text="Chuyên đề nổi bật" /> */}

      <Card style={{ marginBottom: 24 }} title="Các chuyên đề nổi bật">
        <Table
          columns={columns}
          dataSource={data}
          pagination={false}
          rowKey={(record, index) => index.toString()}
        />
      </Card>
    </div>
  );
}
