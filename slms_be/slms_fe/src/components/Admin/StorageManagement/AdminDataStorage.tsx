import React, { useEffect, useState } from 'react';
import {
  Table,
  Progress,
  Button,
  Typography,
  message,
  Alert,
  Card,
  Input,
} from 'antd';
import axiosInstance from '../../../configs/AxiosConfig';
import { WarningOutlined } from '@ant-design/icons';

const { Title, Text } = Typography;
const { Search } = Input;

interface UserStorageInfo {
  userId: string;
  userName: string;
  email: string;
  usedSpaceGB: number;
  totalTopics: number;
}

interface ApiResponse {
  pageIndex: number;
  count: number;
  totalPages: number;
  totalCount: number;
  items: any[];
}

const AdminDataStoragePanel: React.FC = () => {
  const [totalUsed, setTotalUsed] = useState(0);

  const [maxTotal, setMaxTotal] = useState(1);

  const [userData, setUserData] = useState<UserStorageInfo[]>([]);

  const [loading, setLoading] = useState(false);

  const [loadingWarn, setLoadingWarn] = useState<{ [key: string]: boolean }>(
    {}
  );

  const [pagination, setPagination] = useState({
    current: 1,
    pageSize: 10,
    total: 0,
  });
  const [searchName, setSearchName] = useState('');

  const fetchSystemStorage = async () => {
    try {
      const res = await axiosInstance.get('/System/db-used-space');
      setTotalUsed(res.data.usedSpaceGB);
      setMaxTotal(res.data.maxSizeGB);
    } catch {
      message.error('Không thể lấy thông tin dung lượng hệ thống');
    }
  };

  const fetchUserStorage = async (
    pageIndex = 1,
    pageSize = 10,
    search = ''
  ) => {
    setLoading(true);
    try {
      const res = await axiosInstance.get<ApiResponse>(
        `/TopicDataUsages/UserDataConsume`,
        {
          params: {
            pageIndex,
            pageSize,
            searchName: search,
          },
        }
      );

      // map dữ liệu từ API sang model của bảng
      const mappedData: UserStorageInfo[] = res.data.items.map((item) => ({
        userId: item.id,
        userName: item.name,
        email: item.email,
        usedSpaceGB: item.usedDataInMb / 1024,
        totalTopics: item.totalTopics,
      }));

      setUserData(mappedData);
      setPagination({
        current: res.data.pageIndex,
        pageSize,
        total: res.data.totalCount,
      });
    } catch {
      message.error('Không thể lấy dữ liệu người dùng');
    } finally {
      setLoading(false);
    }
  };

  const handleWarnUser = async (userId: string) => {
    const idKey = String(userId);
    setLoadingWarn((prev) => ({ ...prev, [idKey]: true }));
    try {
      const payload = {
        title: 'Cảnh báo dung lượng',
        message:
          'Dung lượng lưu trữ của bạn đã vượt mức cho phép. Vui lòng giải phóng bớt dữ liệu.',
        messageCode: 'STORAGE_WARNING',
        sentDate: new Date().toISOString(),
        notificationType: 0,
        link: '',
        userIds: [userId],
        data: '',
      };

      const response = await axiosInstance.post(
        '/StorageNotification/notification',
        payload
      );

      if (response.data.statusCode === '200') {
        message.success('Đã gửi cảnh báo thành công');
      }
    } catch {
      message.error('Gửi cảnh báo thất bại');
    } finally {
      setLoadingWarn((prev) => ({ ...prev, [idKey]: false }));
    }
  };

  useEffect(() => {
    fetchSystemStorage();
  }, []); // chỉ chạy 1 lần để lấy thông tin hệ thống

  useEffect(() => {
    fetchUserStorage(pagination.current, pagination.pageSize, searchName);
  }, [pagination.current, pagination.pageSize, searchName]);

  const handleTableChange = (pag: any) => {
    setPagination((prev) => ({
      ...prev,
      current: pag.current,
      pageSize: pagination.pageSize,
    }));
  };

  const handleSearch = (value: string) => {
    setPagination((prev) => ({ ...prev, current: 1 }));
    setSearchName(value);
  };

  const columns = [
    {
      title: 'STT',
      key: 'index',
      render: (_: any, __: any, index: number) =>
        (pagination.current - 1) * pagination.pageSize + index + 1,
    },
    {
      title: 'Tên',
      dataIndex: 'userName',
      key: 'userName',
    },
    {
      title: 'Email',
      dataIndex: 'email',
      key: 'email',
    },
    {
      title: 'Số chuyên đề theo dõi',
      dataIndex: 'totalTopics',
      key: 'totalTopics',
    },
    {
      title: 'Đã dùng (GB)',
      dataIndex: 'usedSpaceGB',
      key: 'usedSpaceGB',
      render: (value: number) => value.toFixed(4),
    },
    {
      title: 'Hành động',
      key: 'action',
      render: (_: any, record: UserStorageInfo) => {
        const idKey = String(record.userId);
        return (
          <Button
            danger
            icon={<WarningOutlined />}
            onClick={() => handleWarnUser(record.userId)}
            loading={loadingWarn[idKey] || false}
            disabled={record.usedSpaceGB == 0}
          >
            Cảnh báo
          </Button>
        );
      },
    },
  ];

  return (
    <div style={{ padding: 24 }}>
      <Card style={{ marginBottom: 24 }}>
        <Title level={4}>Tổng quan hệ thống</Title>
        <Text strong>Dung lượng đã dùng: </Text> {totalUsed.toFixed(2)} /{' '}
        {maxTotal.toFixed(2)} GB
        <Progress
          percent={Math.round((totalUsed / maxTotal) * 100)}
          strokeColor={totalUsed / maxTotal > 0.8 ? '#ff4d4f' : '#1677ff'}
        />
        {totalUsed / maxTotal > 0.8 && (
          <Alert
            type="warning"
            message="Cảnh báo: Dung lượng hệ thống vượt ngưỡng 80%"
            showIcon
            style={{ marginTop: 8 }}
          />
        )}
      </Card>

      <Card>
        <Title level={5}>Dung lượng theo người dùng</Title>
        <Search
          placeholder="Tìm kiếm theo tên"
          allowClear
          onSearch={handleSearch}
          style={{ width: 300, marginBottom: 16 }}
        />
        <Table
          columns={columns}
          dataSource={userData}
          rowKey="userId"
          loading={loading}
          pagination={{
            current: pagination.current,
            pageSize: pagination.pageSize,
            total: pagination.total,
          }}
          onChange={handleTableChange}
        />
      </Card>
    </div>
  );
};

export default AdminDataStoragePanel;
