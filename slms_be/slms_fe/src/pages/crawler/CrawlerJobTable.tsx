import {
  Table,
  Button,
  Space,
  Tag,
  Progress,
  Tooltip,
  Modal,
  message,
  Card,
} from 'antd';
import {
  PlayCircleOutlined,
  LoadingOutlined,
  EyeOutlined,
  DeleteOutlined,
  ClockCircleOutlined,
  CheckCircleOutlined,
} from '@ant-design/icons';
import dayjs from 'dayjs';
import { Dispatch, SetStateAction } from 'react';
import { StatusCrawling } from '../../types/crawler/enum/crawler.enum';
import { CrawlerJob } from '../../types/crawler/interface/crawler.interface';
import { api } from '../../helper/Post';

interface Props {
  jobs: CrawlerJob[];
  pagination: { current: number; pageSize: number };
  setPagination: Dispatch<
    SetStateAction<{ current: number; pageSize: number }>
  >;
  loadingJobIds: Record<string, string>;
  setLoadingJobIds: Dispatch<SetStateAction<Record<string, boolean>>>;
  onViewPosts: (topicId: string) => void;
  onDeleteSuccess: () => void;
}

const CrawlerJobsTable = ({
  jobs,
  pagination,
  setPagination,
  loadingJobIds,
  setLoadingJobIds,
  onViewPosts,
  onDeleteSuccess,
}: Props) => {
  const handleStartCrawl = async (id: string) => {
    try {
      setLoadingJobIds((prev) => ({ ...prev, [id]: true }));

      await api.crawlDataByTopicId(id);

      // onStartCrawl();
    } catch (error) {
      message.error('Có lỗi đã xảy ra khi thu thập');
      throw error;
    } finally {
      setLoadingJobIds((prev) => {
        const updated = { ...prev };
        delete updated[id]; // Xóa trạng thái loading khi xong
        return updated;
      });
    }
  };

  const handleDeleteTopic = (id: string) => {
    Modal.confirm({
      title: 'Xác nhận xóa',
      content: 'Bạn có chắc chắn muốn xóa chuyên đề này không?',
      okText: 'Xóa',
      okType: 'danger',
      cancelText: 'Hủy',
      onOk: async () => {
        try {
          await api.deleteTopicById(id);
          message.success('xóa chuyên đề thành công');
          onDeleteSuccess();
        } catch (error) {
          message.error('Có lỗi đã xảy ra khi xóa chuyên đề');
          throw error;
        }
      },
    });
  };

  const getStatusConfig = (status: StatusCrawling) => {
    switch (status) {
      case StatusCrawling.Running:
        return {
          color: 'processing',
          icon: <LoadingOutlined />,
          text: 'Đang chạy',
        };
      case StatusCrawling.Completed:
        return {
          color: 'success',
          icon: <CheckCircleOutlined />,
          text: 'Đã hoàn thành',
        };
      case StatusCrawling.Pending:
      default:
        return {
          color: 'default',
          icon: <ClockCircleOutlined />,
          text: 'Chờ thực hiện',
        };
    }
  };

  const columns = [
    {
      title: 'STT',
      dataIndex: 'index',
      key: 'index',
      width: '5%',
      align: 'center' as const,
      render: (_: unknown, __: CrawlerJob, index: number) =>
        (pagination.current - 1) * pagination.pageSize + index + 1,
    },
    {
      title: 'Tên chuyên đề',
      dataIndex: 'name',
      key: 'name',
      render: (text: string, record: CrawlerJob) => (
        <div>
          <div className="font-semibold">{text}</div>
          <div className="text-xs text-gray-500">
            Từ khóa:{' '}
            {record.keywordsList?.map((k) => k.keyword).join(', ') || 'N/A'}
          </div>
        </div>
      ),
    },
    {
      title: 'Trạng thái',
      dataIndex: 'status',
      key: 'status',
      fontWeight: 700,
      render: (status: StatusCrawling) => {
        const config = getStatusConfig(status);
        return (
          <Tag color={config.color} icon={config.icon}>
            {config.text}
          </Tag>
        );
      },
    },
    {
      title: 'Tiến độ',
      key: 'progress',
      width: 150,
      render: (record: CrawlerJob) => (
        <Progress
          percent={Math.round(record.progress)}
          size="small"
          format={(percent) => <span className="text-xs">{percent}%</span>}
        />
      ),
    },
    {
      title: 'Thời gian',
      key: 'time',
      width: 230,
      render: (record: CrawlerJob) => (
        <div className="text-sm">
          <div>
            Lần cuối: {dayjs(record.lastCrawlDate).format('HH:mm DD/MM')}
          </div>
          <div className="text-xs text-gray-400">
            Ngày tạo: {dayjs(record.createdDate).format('DD/MM/YYYY')}
          </div>
        </div>
      ),
    },
    {
      title: 'Hành động',
      key: 'actions',
      render: (record: CrawlerJob) => {
        const isLoading = loadingJobIds[record.id] === true;
        const status = record.status;

        const isRunning = status === StatusCrawling.Running;
        const isPending = status === StatusCrawling.Pending;

        const isCompleted = status === StatusCrawling.Completed;

        return (
          <Space>
            {isPending && (
              <Button
                type="primary"
                icon={<PlayCircleOutlined />}
                onClick={() => handleStartCrawl(record.id)}
                loading={isLoading}
                disabled={isLoading}
              >
                Thu thập
              </Button>
            )}

            {isCompleted && (
              <Button
                type="primary"
                icon={<PlayCircleOutlined />}
                onClick={() => handleStartCrawl(record.id)}
                loading={!!isLoading}
                disabled={!!isLoading}
              >
                Thu thập lại
              </Button>
            )}

            {isRunning && (
              <Button
                type="primary"
                icon={<LoadingOutlined />}
                disabled
                loading
              >
                Đang chạy...
              </Button>
            )}

            <Tooltip title="Xem chi tiết">
              <Button
                icon={<EyeOutlined />}
                onClick={() => onViewPosts(record.id)}
              >
                Xem bài đăng
              </Button>
            </Tooltip>
          </Space>
        );
      },
    },
  ];

  return (
    <Card>
      <Table
        columns={columns}
        dataSource={jobs}
        rowKey="id"
        pagination={{
          current: pagination.current,
          pageSize: pagination.pageSize,
          total: jobs.length,
          onChange: (page, pageSize) =>
            setPagination({ current: page, pageSize }),
        }}
        scroll={{ x: 900 }}
      />
    </Card>
  );
};

export default CrawlerJobsTable;
