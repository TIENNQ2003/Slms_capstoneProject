import React, { useEffect, useState } from 'react';
import {
  Typography,
  Flex,
  Input,
  Button,
  Modal,
  message,
  Card,
  Table,
} from 'antd';
import { FileTextOutlined, PlusOutlined } from '@ant-design/icons';
import axiosInstance from '../../configs/AxiosConfig';
import { ApiKeyEdit } from '../../components/Admin/ApiManagement/ApiKeyEdit';
import { ApiKeyCreate } from '../../components/Admin/ApiManagement/ApiKeyCreate';
import ApiKeyCell from '../../components/Admin/ApiManagement/ApiKeyCell';

const { Title, Text } = Typography;

interface ApiKeyItem {
  id: string;
  platform: string;
  type: number; // sửa lại là number
  quotaLimit: number;
  expiresAt: string;
  resetCycle: string;
  note: string;
  apiKey: string;
  paymentLink: string;
  usageLink: string;
}

const ApiManagement: React.FC = () => {
  const [data, setData] = useState<ApiKeyItem[]>([]);
  const [loading, setLoading] = useState(false);
  const [editingItem, setEditingItem] = useState<ApiKeyItem | null>(null);
  const [isModalVisible, setIsModalVisible] = useState(false);
  const [deletingRowId, setDeletingRowId] = useState<string | null>(null);
  const [apiKeyVisible, setApiKeyVisible] = useState<Record<string, boolean>>(
    {}
  );

  const toggleKeyVisibility = (id: string) => {
    setApiKeyVisible((prev) => ({
      ...prev,
      [id]: !prev[id],
    }));
  };
  const fetchApiKeyAdmin = async () => {
    try {
      setLoading(true);
      const response = await axiosInstance.get('/admin/api-key');
      setData(response.data.items || []);
    } catch (error) {
      message.error('Đã xảy ra lỗi khi lấy dữ liệu api');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchApiKeyAdmin();
  }, []);

  const handleEdit = (record: ApiKeyItem) => {
    setEditingItem(record);
    setIsModalVisible(true);
  };

  const handleDelete = (record: ApiKeyItem) => {
    Modal.confirm({
      title: 'Xác nhận xóa api này?',
      content: `Api này sẽ bị xóa khỏi danh sách.`,
      okText: 'Xóa',
      okType: 'danger',
      cancelText: 'Hủy',
      onOk: async () => {
        setDeletingRowId(record.id);
        try {
          await axiosInstance.delete(`/admin/api-key/${record.id}`);
          message.success('Xóa API thành công');
          fetchApiKeyAdmin();
        } catch {
          message.error('Đã xảy ra lỗi khi xóa API');
        } finally {
          setDeletingRowId(null);
        }
      },
    });
  };

  const handleAddNew = () => {
    setEditingItem(null);
    setIsModalVisible(true);
  };

  const handleModalClose = () => {
    setIsModalVisible(false);
    setEditingItem(null);
  };

  const columns = [
    {
      title: 'Nền tảng',
      dataIndex: 'platform',
      key: 'platform',
    },
    {
      title: 'Trang thanh toán',
      dataIndex: 'paymentLink',
      key: 'paymentLink',
    },
    {
      title: 'Mã API',
      key: 'apiKey',
      render: (_: any, record: ApiKeyItem) => (
        <ApiKeyCell
          apiKey={record.apiKey}
          visible={!!apiKeyVisible[record.id]}
        />
      ),
    },
    {
      title: 'Hiện/Ẩn',
      key: 'toggle',
      render: (_: any, record: ApiKeyItem) => (
        <Button type="link" onClick={() => toggleKeyVisibility(record.id)}>
          {apiKeyVisible[record.id] ? 'Ẩn' : 'Hiện'}
        </Button>
      ),
    },
    {
      title: 'Thao tác',
      key: 'action',
      render: (_: any, record: ApiKeyItem) => (
        <Flex gap={8}>
          <Button type="link" onClick={() => handleEdit(record)}>
            Cập nhật
          </Button>
          <Button
            type="link"
            danger
            loading={deletingRowId === record.id}
            onClick={() => handleDelete(record)}
          >
            Xóa
          </Button>
        </Flex>
      ),
    },
  ];

  return (
    <Card>
      <Flex vertical gap={16}>
        <Flex justify="space-between" align="center">
          <Title level={3}>
            <FileTextOutlined /> Quản lý Api
          </Title>
          <Button type="primary" icon={<PlusOutlined />} onClick={handleAddNew}>
            Thêm mới
          </Button>
        </Flex>

        <Table
          columns={columns}
          dataSource={data}
          rowKey="id"
          loading={loading}
          pagination={false}
        />

        {isModalVisible && editingItem === null && (
          <ApiKeyCreate
            open={true}
            onClose={handleModalClose}
            onSuccess={fetchApiKeyAdmin}
          />
        )}

        {isModalVisible && editingItem !== null && (
          <ApiKeyEdit
            open={true}
            onClose={handleModalClose}
            onSuccess={fetchApiKeyAdmin}
            initialData={editingItem}
          />
        )}
      </Flex>
    </Card>
  );
};

export default ApiManagement;
