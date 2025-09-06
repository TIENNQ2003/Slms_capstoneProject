import { Typography, Table, Card, Row, Col, Tag, Button, Spin, Progress, Space, Tooltip, Drawer } from 'antd';
import { useParams } from 'react-router-dom';
import { useEffect, useState } from 'react';
import axiosInstance from '../../configs/AxiosConfig';
import { BarChartOutlined, MoreOutlined } from '@ant-design/icons';
import BackBtnIcon from '../../components/BackBtn/BackBtnIcon';
import ApiKeyUsageStatistic from '../../components/ApiPage/ApiKeyUsageStatistic';

const { Title, Text } = Typography;

interface ApiKeyItem {
    id: string;
    platform: string;
    type: number;
    quotaLimit: number;
    quotaUsed: number;
    currentUsage: number;
    note: string;
    status: number;
    paymentLink: string;
    usageLink: string;
}

const renderApiKeyType = (type?: number) => {
    switch (type) {
        case 0:
            return <span>Request</span>;
        case 1:
            return <span>Quota</span>;
        case 2:
            return <span>Result</span>;
        case 3:
            return <span>Token</span>;
        default:
            return <span>Unknown</span>;
    }
};

const renderApiKeyStatus = (status?: number) => {
    switch (status) {
        case 0:
            return <Tag color="green" style={{ width: 90, textAlign: 'center' }}>Hoạt động</Tag>;
        case 1:
            return <Tag color="orange" style={{ width: 90, textAlign: 'center' }}>Cảnh báo</Tag>;
        case 2:
            return <Tag color="red" style={{ width: 90, textAlign: 'center' }}>Vượt giới hạn</Tag>;
        default:
            return <Tag color="default" style={{ width: 90, textAlign: 'center' }}>Unknown</Tag>;
    }
};

const ApiDetailPage = () => {
    const { id } = useParams();
    const [loading, setLoading] = useState(false);
    const [apiKeys, setApiKeys] = useState<ApiKeyItem[]>([]);
    const [isDrawerVisible, setIsDrawerVisible] = useState(false);
    const [selectedApiKeyId, setSelectedApiKeyId] = useState<string | null>(null);
    const openChartDrawer = (apiKeyId: string) => {
        setSelectedApiKeyId(apiKeyId);
        setIsDrawerVisible(true);
    };

    const closeDrawer = () => {
        setIsDrawerVisible(false);
    };
    const fetchApiKeyUsage = async (id?: string) => {
        setLoading(true);
        try {
            const response = await axiosInstance.get(`/api-key/${id}`);
            const data = response.data.data;
            // Nếu dữ liệu trả về là 1 item thay vì array
            setApiKeys(data ? [data] : []);
        } catch (err) {
            console.error(err);
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchApiKeyUsage(id);
    }, [id]);

    const columns = [
        {
            title: 'Tên Api',
            dataIndex: 'note',
            key: 'note',
            width: 280,
        },
        {
            title: 'Đơn vị tính',
            dataIndex: 'type',
            key: 'type',
            width: 120,
            render: (type: number) => type == null ? '-' : renderApiKeyType(type),
        },
        {
            title: 'Giá trị tối đa',
            dataIndex: 'quotaLimit',
            key: 'quotaLimit',
            width: 130,
            render: (value: number) => (
                <span style={{ color: '#000' }}>{value == null ? '-' : value.toLocaleString('en-US')}</span>
            ),
        },
        {
            title: 'Mức dùng hiện tại (%)',
            key: 'usagePercent',
            width: 180,
            render: (_: any, record: ApiKeyItem) => {
                const { quotaUsed, quotaLimit } = record;

                if (quotaUsed == null || quotaLimit == null) {
                    return '-';
                }

                const percent = Math.round((quotaUsed / (quotaLimit || 1)) * 100);

                return (
                    <Progress
                        percent={isNaN(percent) ? 0 : percent}
                        size="default"
                        status="active"
                        strokeColor={
                            percent > 90 ? '#ff4d4f' : percent > 80 ? '#faad14' : undefined
                        }
                    />
                );
            },
        }
        ,
        {
            title: 'Mức dùng hiện tại',
            dataIndex: 'quotaUsed',
            key: 'quotaUsed',
            width: 180,
            render: (value: number) => (
                <span>{value == null ? '-' : value.toLocaleString('en-US')}</span>
            ),
        },
        {
            title: 'Trạng thái Api',
            dataIndex: 'status',
            key: 'status',
            width: 140,
            render: (status: number) => renderApiKeyStatus(status),
        },

        {
            title: '',
            width: 100,
            render: (_: any, record: ApiKeyItem) => (
                <Space style={{ columnGap: 3 }}>
                    <Tooltip
                        title={<span style={{ color: '#000' }}>Xem chi tiết</span>}
                        overlayInnerStyle={{ backgroundColor: '#fff', color: '#000' }}
                    >
                        <Button
                            style={{ border: 'none' }}
                            onClick={() => openChartDrawer(record.id)}
                            disabled={record.quotaLimit === null}
                        >
                            <BarChartOutlined style={{ fontSize: '22px', color: '#000000a8', padding: 0 }} />
                        </Button>
                    </Tooltip>

                    <Tooltip
                        title={<span style={{ color: '#000' }}>Đến trang chi tiết</span>}
                        overlayInnerStyle={{ backgroundColor: '#fff', color: '#000' }}
                    >
                        <Button
                            style={{ border: 'none' }}
                            icon={<MoreOutlined style={{ fontSize: '20px', color: '#000000a8' }} />}
                            onClick={() => window.open(record.usageLink, '_blank')}
                        />
                    </Tooltip>
                </Space>
            ),
        }

    ];

    return (
        <div style={{ padding: 32, background: 'white', borderRadius: '16px' }}>
            <Row justify="space-between" align="middle" style={{ marginBottom: 24 }}>
                <div style={{ display: 'flex', alignContent: 'center' }}>
                    <BackBtnIcon to="/admin/report-api" /> <Title level={3} style={{ margin: '0', marginLeft: '15px' }}>Chi tiết về api</Title>
                </div>
            </Row>

            <Spin spinning={loading}>
                <Table
                    columns={columns}
                    dataSource={apiKeys}
                    rowKey="id"
                    pagination={false}
                />
            </Spin>
            <Drawer
                title="Thống kê sử dụng API"
                placement="right"
                width="40%"
                onClose={closeDrawer}
                open={isDrawerVisible}
                bodyStyle={{ padding: 24 }}
            >
                {selectedApiKeyId && (
                    <ApiKeyUsageStatistic apiKeyId={selectedApiKeyId} />
                )}
            </Drawer>
        </div>
    );
};

export default ApiDetailPage;
