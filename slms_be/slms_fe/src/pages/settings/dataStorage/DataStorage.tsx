import React, { useState, useEffect } from 'react';
import {
  Modal,
  Tabs,
  Checkbox,
  Button,
  Typography,
  Popconfirm,
  message,
  Table,
} from 'antd';
import { DeleteOutlined } from '@ant-design/icons';
import './DataStorage.css';
import dayjs from 'dayjs';
import relativeTime from 'dayjs/plugin/relativeTime';
import 'dayjs/locale/vi';
import axiosInstance from '../../../configs/AxiosConfig';

dayjs.extend(relativeTime);
dayjs.locale('vi');

const { Text } = Typography;

interface TopicUsage {
  id: string;
  name: string;
  usedDataInMb: number;
  createdDate: string;
  lastUpdatedDate: string;
}

interface Props {
  open: boolean;
  onCancel: () => void;
}

const DataStorageModal: React.FC<Props> = ({ open, onCancel }) => {
  const [topics, setTopics] = useState<TopicUsage[]>([]);

  const [loading, setLoading] = useState(false);

  const [pageIndex, setPageIndex] = useState(1);

  const [pageSize, setPageSize] = useState(10);

  const [total, setTotal] = useState(0);

  const [updateLoading, setUpdateLoading] = useState(false);

  const [deleteLoading, setDeleteLoading] = useState(false);

  const [selectedTopics, setSelectedTopics] = useState<string[]>([]);

  const fetchTopics = async (page: number = 1, size: number = 10) => {
    setLoading(true);
    try {
      const res = await axiosInstance.get('/TopicDataUsages/TopicDataConsume', {
        params: { pageIndex: page, pageSize: size },
      });

      const data = res.data.items.map((item: TopicUsage) => ({
        ...item,
        usedDataInMb: item.usedDataInMb / 1024, // chuyển từ MB -> GB
      }));

      setTopics(data);
      setTotal(res.data.totalCount);
    } catch (error) {
      message.error('Lỗi khi tải danh sách topic');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    if (open) {
      fetchTopics(pageIndex, pageSize);
    }
  }, [open]);

  const handleSelectAll = (checked: boolean) => {
    setSelectedTopics(checked ? topics.map((t) => t.id) : []);
  };

  const handleUpdateSelectedData = async () => {
    setUpdateLoading(true);
    try {
      const res = await axiosInstance.post(
        '/TopicDataUsages/UpdateTopicDataUsage',
        {
          topicIds: selectedTopics,
        }
      );
      if (res.data.statusCode === '200') {
        message.success(`Đã cập nhật ${selectedTopics.length} chuyên đề`);
        fetchTopics(pageIndex, pageSize);
      } else {
        message.error('Cập nhật thất bại');
      }
    } catch {
      message.error('Lỗi khi cập nhật chuyên đề');
    } finally {
      setUpdateLoading(false);
    }
  };

  const handleDeleteTopic = async (topicId: string) => {
    setDeleteLoading(true);
    try {
      const response = await axiosInstance.delete('/Topics/ClearTopicsByIds', {
        data: { topicIds: [topicId] },
      });

      if (response.data.statusCode === '200') {
        setTopics(topics.filter((t) => t.id !== topicId));
        setSelectedTopics(selectedTopics.filter((id) => id !== topicId));
        message.success('Đã xóa chuyên đề thành công');
      } else {
        message.error('Không thể xóa chuyên đề');
      }
    } catch (error) {
      message.error('Lỗi khi xóa chuyên đề');
      console.error('Error deleting topic:', error);
    } finally {
      setDeleteLoading(false);
    }
  };

  const handleClearSelectedData = async () => {
    try {
      const response = await axiosInstance.delete('/Topics/ClearTopicsByIds', {
        data: { topicIds: selectedTopics },
      });
      if (response.data.statusCode === '200') {
        setTopics((prev) => prev.filter((t) => !selectedTopics.includes(t.id)));
        setSelectedTopics([]);
        message.success(`Đã xóa ${selectedTopics.length} chuyên đề thành công`);
      }
    } catch {
      message.error('Lỗi khi xóa các topic đã chọn');
    }
  };

  const columns = [
    {
      title: 'STT',
      render: (_: any, __: any, index: number) =>
        (pageIndex - 1) * pageSize + index + 1,
      width: 60,
    },
    { title: 'Tên chuyên đề', dataIndex: 'name', key: 'name' },
    {
      title: 'Dung lượng (GB)',
      dataIndex: 'usedDataInMb',
      render: (val: number) => val.toFixed(4),
    },
    {
      title: 'Ngày tạo',
      dataIndex: 'createdDate',
      render: (val: string) => dayjs(val).format('DD/MM/YYYY'),
    },
    {
      title: 'Cập nhật lần cuối',
      dataIndex: 'lastUpdatedDate',
      render: (val?: string) => (val ? dayjs(val).fromNow() : 'Chưa cập nhật'),
    },
    {
      title: 'Hành động',
      render: (_: any, record: TopicUsage) => (
        <Popconfirm
          title="Xóa chuyên đề này?"
          onConfirm={() => handleDeleteTopic(record.id)}
          okText="Xóa"
          cancelText="Hủy"
          okButtonProps={{ danger: true }}
        >
          <DeleteOutlined />
        </Popconfirm>
      ),
    },
  ];

  const tabItems = [
    {
      key: '1',
      label: 'Quản lý dữ liệu',
      children: (
        <div className="data-management-content">
          {/* Action Section */}
          <div
            className="action-section"
            style={{
              display: 'flex',
              alignItems: 'center',
              justifyContent: 'space-between', // tách checkbox và nhóm nút
              marginBottom: 10,
              paddingRight: 24,
            }}
          >
            <Checkbox
              onChange={(e) => handleSelectAll(e.target.checked)}
              checked={
                selectedTopics.length === topics.length && topics.length > 0
              }
              indeterminate={
                selectedTopics.length > 0 &&
                selectedTopics.length < topics.length
              }
            >
              <Text strong>Chọn tất cả ({topics.length})</Text>
            </Checkbox>

            <div style={{ display: 'flex', gap: 12 }}>
              {/* Nút Cập nhật */}

              <Button
                type="default"
                onClick={handleUpdateSelectedData}
                disabled={selectedTopics.length === 0}
                loading={updateLoading}
              >
                Cập nhật ({selectedTopics.length})
              </Button>

              {/* Nút Xóa */}
              <Popconfirm
                title={`Xóa ${selectedTopics.length} chuyên đề đã chọn?`}
                onConfirm={handleClearSelectedData}
                okText="Xóa"
                cancelText="Hủy"
                okButtonProps={{ danger: true }}
                disabled={selectedTopics.length === 0}
              >
                <Button
                  type="primary"
                  danger
                  disabled={selectedTopics.length === 0}
                  loading={deleteLoading}
                >
                  Xóa đã chọn ({selectedTopics.length})
                </Button>
              </Popconfirm>
            </div>
          </div>

          {/* Table */}
          <Table
            rowKey="id"
            columns={columns}
            dataSource={topics}
            loading={loading}
            rowSelection={{
              selectedRowKeys: selectedTopics,
              onChange: (selectedRowKeys) => {
                setSelectedTopics(selectedRowKeys as string[]);
              },
            }}
            pagination={{
              current: pageIndex,
              pageSize,
              total,
              onChange: (page, size) => {
                setPageIndex(page);
                setPageSize(size || pageSize);
                fetchTopics(page, size || pageSize);
              },
            }}
            scroll={{ y: 350 }}
          />
        </div>
      ),
    },
  ];

  return (
    <Modal
      open={open}
      onCancel={onCancel}
      footer={null}
      width={1100}
      className="data-storage-modal"
      destroyOnClose
    >
      <Tabs
        defaultActiveKey="1"
        type="card"
        tabPosition="left"
        items={tabItems}
        className="vertical-tabs"
      />
    </Modal>
  );
};

export default DataStorageModal;
