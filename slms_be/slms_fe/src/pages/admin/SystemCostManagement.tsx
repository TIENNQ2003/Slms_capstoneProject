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
import dayjs from 'dayjs';
import { SystemCostCreate } from '../../components/Admin/SystemCost/SystemCostCreate';
import { SystemCostEdit } from '../../components/Admin/SystemCost/SystemCostEdit';

const { Title, Text } = Typography;

interface SystemCostItem {
    id: string;
    systemName: string;
    systemPlatform: string;
    systemProducer: string;
    currentPackage: string;
    costByMonth: number;
    subcribedDate: string;
    note: string;
}

const SystemCostManagement: React.FC = () => {
    const [data, setData] = useState<SystemCostItem[]>([]);
    const [loading, setLoading] = useState(false);
    const [editingItem, setEditingItem] = useState<SystemCostItem | null>(null);
    const [isModalVisible, setIsModalVisible] = useState(false);
    const [deletingRowId, setDeletingRowId] = useState<string | null>(null);

    const fetchCosts = async () => {
        try {
            setLoading(true);
            const response = await axiosInstance.get('/admin/SystemCostStatistics');
            setData(response.data.items || []);
        } catch (error) {
            message.error('Lỗi khi lấy dữ liệu chi phí hệ thống');
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchCosts();
    }, []);

    const totalCost = data.reduce((sum, item) => sum + item.costByMonth, 0);

    const handleEdit = (record: SystemCostItem) => {
        setEditingItem(record);
        setIsModalVisible(true);
    };

    const handleDelete = (record: SystemCostItem) => {
        Modal.confirm({
            title: 'Xác nhận xóa dịch vụ này?',
            content: `${record.systemName} sẽ bị xóa khỏi danh sách.`,
            okText: 'Xóa',
            okType: 'danger',
            cancelText: 'Hủy',
            onOk: async () => {
                setDeletingRowId(record.id);
                try {
                    await axiosInstance.delete(`/admin/SystemCostStatistics/${record.id}`);
                    message.success('Xóa thành công');
                    fetchCosts();
                } catch {
                    message.error('Xóa thất bại');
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
            dataIndex: 'systemPlatform',
            key: 'systemPlatform',
        },
        {
            title: 'Tên dịch vụ',
            dataIndex: 'systemName',
            key: 'systemName',
        },
        {
            title: 'Nhà cung cấp',
            dataIndex: 'systemProducer',
            key: 'systemProducer',
        },
        {
            title: 'Gói hiện tại',
            dataIndex: 'currentPackage',
            key: 'currentPackage',
        },
        {
            title: 'Chi phí / tháng',
            dataIndex: 'costByMonth',
            key: 'costByMonth',
            render: (value: number) => `${value.toLocaleString()} đ`,
        },
        {
            title: 'Ngày đăng ký',
            dataIndex: 'subcribedDate',
            key: 'subcribedDate',
            render: (value: string) => dayjs(value).format('DD/MM/YYYY'),
        },
        {
            title: 'Ghi chú',
            dataIndex: 'note',
            key: 'note',
            render: (text: string) => text || '—',
        },
        {
            title: 'Thao tác',
            key: 'action',
            render: (_: any, record: SystemCostItem) => (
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
                        <FileTextOutlined /> Quản lý chi phí hệ thống
                    </Title>
                    <Button type="primary" icon={<PlusOutlined />} onClick={handleAddNew}>
                        Thêm mới
                    </Button>
                </Flex>

                <Card style={{ background: '#f6ffed', borderColor: '#b7eb8f' }}>
                    <Text strong>Tổng chi phí hàng tháng: </Text>
                    <Text type="danger" style={{ fontSize: 18 }}>
                        {totalCost.toLocaleString()} đ
                    </Text>
                </Card>

                <Table
                    columns={columns}
                    dataSource={data}
                    rowKey="id"
                    loading={loading}
                    pagination={false}
                />

                {isModalVisible && editingItem === null && (
                    <SystemCostCreate
                        open={true}
                        onClose={handleModalClose}
                        onSuccess={fetchCosts}
                    />
                )}

                {isModalVisible && editingItem !== null && (
                    <SystemCostEdit
                        open={true}
                        onClose={handleModalClose}
                        onSuccess={fetchCosts}
                        initialData={editingItem}
                    />
                )}
            </Flex>
        </Card>
    );
};

export default SystemCostManagement;
