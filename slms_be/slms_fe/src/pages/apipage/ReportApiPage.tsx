import { useEffect, useState, useCallback } from 'react';
import { useNavigate } from 'react-router-dom';
import { Modal } from 'antd';
import {
  Table,
  Progress,
  Typography,
  Spin,
  Tag,
  Button,
  message,
  Space,
  Tooltip,
} from 'antd';
import {
  CheckCircleOutlined,
  EditOutlined,
  FlagFilled,
  LinkOutlined,
  LoadingOutlined,
} from '@ant-design/icons';
import axiosInstance from '../../configs/AxiosConfig';
import {} from './PricingPage.css';
import dayjs from 'dayjs';
import { QuotaLimitEdit } from '../../components/ApiPage/QuotaLimitEdit';
import { useApiKeyStatus } from '../../hooks/ApiKey/UseApiKeyStatus';
import { getCurrentUserId } from '../../services/authService';

const { Title, Text } = Typography;

interface ApiKeyItem {
  id: string;
  platform: string;
  apiKey: string;
  quotaLimit: number;
  quotaUsed: number;
  lastCheckedAt: string;
  expiresAt: string;
  resetCycle: number;
  note: string;
  paymentLink: string;
  isActive: boolean;
  status: number;
}

const ReportApiPage = () => {
  const [apiKeys, setApiKeys] = useState<ApiKeyItem[]>([]);
  const [loading, setLoading] = useState<boolean>(false);
  const [editingItem, setEditingItem] = useState<ApiKeyItem | null>(null);
  const [isModalVisible, setIsModalVisible] = useState(false);
  // Thêm state để track loading status cho từng API key
  const [loadingStatuses, setLoadingStatuses] = useState<Set<string>>(
    new Set()
  );
  const userId = getCurrentUserId();

  // Sử dụng useCallback để đảm bảo fetchApiKeys không bị tạo lại mỗi lần render
  const fetchApiKeys = useCallback(async () => {
    setLoading(true);
    try {
      const res = await axiosInstance.get(`/api-key/user?UserId=${userId}`);
      setApiKeys(res.data.items);
      console.log('[fetchApiKeys] API keys updated:', res.data.items);
    } catch (err) {
      console.error('[fetchApiKeys] Error:', err);
    } finally {
      setLoading(false);
    }
  }, [userId]);

  // Hook lắng nghe SignalR
  useApiKeyStatus((notification) => {
    console.log('[SignalR] Received notification:', notification);
    
    const { status, message: msg, requestId, data, statusCode, messageCode } = notification;
    
    // Thử cả hai cách đặt tên để đảm bảo compatibility
    const apiKeyId = data?.ApiKeyId || data?.ApiKeyId;
    const effectiveRequestId = requestId || data?.requestId || data?.requestId;
    
    console.log('[SignalR] Extracted apiKeyId:', apiKeyId, 'requestId:', effectiveRequestId);
    console.log('[SignalR] Raw data object:', data);
    
    // Chỉ xử lý các thông báo liên quan đến API key status update
    if (messageCode !== 'ApiKeyStatusUpdate') {
      console.log('[SignalR] Ignoring notification with messageCode:', messageCode);
      return;
    }

    const effectiveStatus = status || (statusCode === 200 ? 'completed' : 'error');
    console.log('[SignalR] Processing notification with status:', effectiveStatus, 'for apiKeyId:', apiKeyId);

    switch (effectiveStatus) {
      case 'processing':
        if (apiKeyId) {
          console.log('[SignalR] Setting loading for apiKeyId:', apiKeyId);
          setLoadingStatuses((prev) => {
            const newSet = new Set([...prev, apiKeyId]);
            console.log('[SignalR] Updated loading statuses (processing):', [...newSet]);
            return newSet;
          });
        }
        break;

      case 'completed':
        console.log('[SignalR] Completed case - apiKeyId:', apiKeyId);
        if (apiKeyId) {
          console.log('[SignalR] Removing loading and refreshing data for apiKeyId:', apiKeyId);
          setLoadingStatuses((prev) => {
            const newSet = new Set(prev);
            newSet.delete(apiKeyId);
            console.log('[SignalR] Updated loading statuses (completed):', [...newSet]);
            return newSet;
          });
        } else {
          console.log('[SignalR] No apiKeyId found, clearing all loading states');
          setLoadingStatuses(new Set());
        }
        
        // Refresh dữ liệu - LUÔN gọi fetchApiKeys khi completed
        console.log('[SignalR] Calling fetchApiKeys to refresh data');
        fetchApiKeys();
        break;

      case 'error':
        if (apiKeyId) {
          console.log('[SignalR] Removing loading for failed apiKeyId:', apiKeyId);
          setLoadingStatuses((prev) => {
            const newSet = new Set(prev);
            newSet.delete(apiKeyId);
            console.log('[SignalR] Updated loading statuses (error):', [...newSet]);
            return newSet;
          });
        }
        break;

      default:
        console.log('[SignalR] Default case - statusCode:', statusCode);
        // Fallback logic cho trường hợp statusCode === 200
        if (statusCode === 200) {
          console.log('[SignalR] StatusCode 200 - apiKeyId:', apiKeyId);
          if (apiKeyId) {
            console.log('[SignalR] Default case - removing loading for apiKeyId:', apiKeyId);
            setLoadingStatuses((prev) => {
              const newSet = new Set(prev);
              newSet.delete(apiKeyId);
              console.log('[SignalR] Updated loading statuses (default):', [...newSet]);
              return newSet;
            });
          } else {
            console.log('[SignalR] No apiKeyId found, clearing all loading states');
            setLoadingStatuses(new Set());
          }
          
          console.log('[SignalR] Default case - calling fetchApiKeys');
          fetchApiKeys();
        } else {
          console.log('[SignalR] Unknown notification status:', effectiveStatus, 'statusCode:', statusCode);
        }
    }
  });

  const handleCheckStatus = async (record: ApiKeyItem) => {
    Modal.confirm({
      title: 'Xác nhận kiểm tra trạng thái API',
      content:
        'Việc kiểm tra sẽ tốn một lượng request/quota nhất định. Bạn có chắc chắn muốn tiếp tục?',
      okText: 'Đồng ý',
      cancelText: 'Hủy',
      onOk: async () => {
        try {
          console.log('[handleCheckStatus] Setting loading for apiKeyId:', record.id);
          setLoadingStatuses((prev) => new Set([...prev, record.id]));

          const response = await axiosInstance.post(`/api-key/check-status/${record.id}`);
          console.log('[handleCheckStatus] API call successful:', response.data);
        } catch (error) {
          console.error('[handleCheckStatus] API call failed:', error);
          
          // Remove loading state on error
          setLoadingStatuses((prev) => {
            const newSet = new Set(prev);
            newSet.delete(record.id);
            return newSet;
          });
        }
      },
    });
  };

  const handleEdit = (record: ApiKeyItem) => {
    setEditingItem(record);
    setIsModalVisible(true);
  };

  const renderApiKeyStatus = (status?: number, record?: ApiKeyItem) => {
    // Kiểm tra xem API key này có đang loading không
    const isLoading = record && loadingStatuses.has(record.id);

    if (isLoading) {
      return (
        <Tag color="blue" style={{ width: 105, textAlign: 'center' }}>
          <LoadingOutlined style={{ marginRight: 4 }} />
          Đang kiểm tra
        </Tag>
      );
    }

    switch (status) {
      case 0:
        return (
          <Tag color="green" style={{ width: 90, textAlign: 'center' }}>
            Hoạt động
          </Tag>
        );
      case 1:
        return (
          <Tag color="orange" style={{ width: 90, textAlign: 'center' }}>
            Cảnh báo
          </Tag>
        );
      case 2:
        return (
          <Tag color="red" style={{ width: 100, textAlign: 'center' }}>
            Vượt giới hạn
          </Tag>
        );
      default:
        return (
          <Tag color="default" style={{ width: 90, textAlign: 'center' }}>
            Unknown
          </Tag>
        );
    }
  };

  const handleModalClose = () => {
    setIsModalVisible(false);
    setEditingItem(null);
  };

  const renderResetAt = (resetCycle?: number) => {
    switch (resetCycle) {
      case 0:
        return <span>Mỗi ngày</span>;
      case 1:
        return <span>Mỗi tháng</span>;
      default:
        return <span>-</span>;
    }
  };

  useEffect(() => {
    console.log('[useEffect] Component mounted, fetching API keys');
    fetchApiKeys();
  }, [fetchApiKeys]);

  // Debug effect để theo dõi loadingStatuses
  useEffect(() => {
    console.log('[Debug] Loading statuses changed:', [...loadingStatuses]);
  }, [loadingStatuses]);

  const navigate = useNavigate();

  const columns = [
    {
      title: 'STT',
      key: 'index',
      render: (_: any, __: ApiKeyItem, index: number) => index + 1,
    },
    {
      title: 'Nền tảng',
      dataIndex: 'platform',
      key: 'platform',
      render: (text: string, record: ApiKeyItem) => (
        <Space>
          <a
            style={{ textDecoration: 'underline', cursor: 'pointer' }}
            onClick={() => navigate(`/admin/report-api/detail/${record.id}`)}
          >
            {text}
          </a>
          {record.isActive && (
            <CheckCircleOutlined style={{ color: 'green' }} />
          )}
        </Space>
      ),
    },
    {
      title: 'Tên Api',
      dataIndex: 'note',
      key: 'note',
    },
    {
      title: 'Trạng thái Api',
      dataIndex: 'status',
      key: 'status',
      width: 140,
      render: (status: number, record: ApiKeyItem) =>
        renderApiKeyStatus(status, record),
    },
    {
      title: 'Ngày hết hạn',
      dataIndex: 'expiresAt',
      key: 'expiresAt',
      render: (value: string | null | undefined) => (
        <div>{value ? dayjs(value).format('DD/MM/YYYY') : '-'}</div>
      ),
    },
    {
      title: 'Làm mới',
      dataIndex: 'resetCycle',
      key: 'resetCycle',
      render: (value: number | undefined) => <div>{renderResetAt(value)}</div>,
    },
    {
      title: 'Hành động',
      align: 'center',
      key: 'action',
      render: (_: any, record: ApiKeyItem) => (
        <>
          <Button
            icon={<LinkOutlined />}
            type="link"
            href={record.paymentLink}
            target="_blank"
          >
            Thanh toán
          </Button>

          <Button
            icon={<EditOutlined />}
            type="link"
            onClick={() => handleEdit(record)}
            disabled={record.quotaLimit == null}
            style={{ color: record.quotaLimit == null ? '#aaa' : undefined }}
          >
            Cập nhật
          </Button>

          <Button
            icon={<FlagFilled />}
            type="link"
            onClick={() => handleCheckStatus(record)}
            loading={loadingStatuses.has(record.id)}
            disabled={loadingStatuses.has(record.id)}
          >
            Kiểm tra
          </Button>
        </>
      ),
    },
  ];

  return (
    <div style={{ padding: 32, background: 'white', borderRadius: '16px' }}>
      <Title level={3}>Quản lý API theo nền tảng</Title>
      <Text>
        Dưới đây là thống kê mức sử dụng cho từng API bạn đã cấu hình.
      </Text>

      <Spin spinning={loading}>
        <Table
          columns={columns}
          dataSource={apiKeys}
          rowKey="id"
          pagination={false}
          style={{ marginTop: 24 }}
        />
      </Spin>

      {isModalVisible && editingItem !== null && (
        <QuotaLimitEdit
          open={true}
          onClose={handleModalClose}
          onSuccess={fetchApiKeys}
          initialData={editingItem}
        />
      )}
    </div>
  );
};

export default ReportApiPage;