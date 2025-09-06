import { Button, Modal, Table, Typography, Card } from 'antd';
import { useEffect, useState } from 'react';
import axiosInstance from '../../../configs/AxiosConfig';
import { PostData } from '../../../types/post/interface/post.interface';
import SectionTitleWithNumber from '../MaterialComponent/SectionTitleWithNumber';
import { WithAIInsight } from '../AIinsightModal/WithAIInsight';
import { useFilterContext } from '../MaterialComponent/StatisticFilterContext';

export default function TopPostsByReactionTable() {
  const [data, setData] = useState<PostData[]>([]);
  const [expandedTitle, setExpandedTitle] = useState<string | null>(null);

  const { filter } = useFilterContext();

  useEffect(() => {
    axiosInstance
      .get('/Statistics/top-posts-by-reaction', { params: filter })
      .then((res) => setData(res.data.data))
      .catch((err) => console.error('API Error:', err));
  }, [filter]);

  const handleShowFullTitle = (title: string) => {
    setExpandedTitle(title);
  };

  const handleCloseModal = () => {
    setExpandedTitle(null);
  };

  const columns = [
    {
      title: 'STT',
      dataIndex: 'index',
      key: 'index',
      render: (_: any, __: any, index: number) => index + 1,
      width: 60,
    },
    {
      title: 'Tiêu đề',
      dataIndex: 'title',
      key: 'title',
      render: (text: string) => {
        const wordCount = text.split(' ').length;
        if (wordCount > 30) {
          const shortText = text.split(' ').slice(0, 30).join(' ') + '...';
          return (
            <>
              <Typography.Paragraph>{shortText}</Typography.Paragraph>
              <Button
                type="link"
                size="small"
                onClick={() => handleShowFullTitle(text)}
              >
                Xem thêm
              </Button>
            </>
          );
        }
        return text;
      },
    },
    {
      title: 'Nguồn',
      dataIndex: 'objectName',
      key: 'objectName',
    },
    {
      title: 'Nền tảng',
      dataIndex: 'postPlatform',
      key: 'postPlatform',
    },
    {
      title: 'Loại nguồn',
      dataIndex: 'objectType',
      key: 'objectType',
    },
    {
      title: 'Tương tác',
      dataIndex: 'reactionCount',
      key: 'reactionCount',
      render: (count: number) => (
        <Typography.Text strong>{count}</Typography.Text>
      ),
    },
  ];

  return (
    <>
      {/* <SectionTitleWithNumber
        number={6}
        text="Bài viết có lượng tương tác nổi bật"
      /> */}

      <Card style={{ marginBottom: 24 }} title="Các bài viết nổi bật">
        <Table
          columns={columns}
          dataSource={data}
          pagination={false}
          rowKey={(record, index) => index.toString()}
        />
      </Card>

      {/* Modal hiển thị full title khi ấn Xem thêm */}
      <Modal
        title="Chi tiết tiêu đề"
        open={!!expandedTitle}
        onCancel={handleCloseModal}
        footer={null}
        width={800}
      >
        <Typography.Paragraph style={{ whiteSpace: 'pre-wrap' }}>
          {expandedTitle}
        </Typography.Paragraph>
      </Modal>
    </>
  );
}
