import { Table, Progress, Typography, Card } from 'antd';
import { useEffect, useState } from 'react';
import axiosInstance from '../../../configs/AxiosConfig';
import { ObjectPostData } from '../../../types/object/interface/object';
import SectionTitleWithNumber from '../MaterialComponent/SectionTitleWithNumber';
import { WithAIInsight } from '../AIinsightModal/WithAIInsight';
import { useFilterContext } from '../MaterialComponent/StatisticFilterContext';

export default function TopObjectsByPostsTable() {
  const [data, setData] = useState<ObjectPostData[]>([]);
  const [totalPostsAll, setTotalPostsAll] = useState<number>(0);

  const { filter } = useFilterContext();

  useEffect(() => {
    axiosInstance
      .get('/Statistics/top-objects-by-posts', {
        params: filter,
      })
      .then((res) => {
        const fetchedData = res.data.data;
        setData(fetchedData);

        const total = fetchedData.reduce(
          (sum: number, item: ObjectPostData) => sum + item.totalPosts,
          0
        );
        setTotalPostsAll(total);
      })
      .catch((err) => console.error('API Error:', err));
  }, [filter]);

  const columns = [
    {
      title: 'STT',
      dataIndex: 'index',
      key: 'index',
      render: (_: ObjectPostData, __: unknown, index: number) => index + 1,
      width: 60,
    },
    {
      title: 'Trang',
      dataIndex: 'objectName',
      key: 'objectName',
    },
    {
      title: 'Nguồn',
      dataIndex: 'objectPlatform',
      key: 'objectPlatform',
    },
    {
      title: 'Số bài viết',
      dataIndex: 'totalPosts',
      key: 'totalPosts',
      render: (value: number) => {
        const percent = totalPostsAll ? (value / totalPostsAll) * 100 : 0;
        return (
          <div>
            <Typography.Text strong>{value} bài</Typography.Text>
            <Progress
              percent={parseFloat(percent.toFixed(1))}
              size="small"
              strokeColor="#1890ff"
            />
          </div>
        );
      },
    },
  ];

  return (
    <div>
      <SectionTitleWithNumber number={5} text="Nguồn đăng tải nổi bật" />

      <Card style={{ marginBottom: 24 }}>
        <Table
          columns={columns}
          dataSource={data}
          pagination={false}
          rowKey={(record) => record.objectId.toString()}
        />
      </Card>
    </div>
  );
}
