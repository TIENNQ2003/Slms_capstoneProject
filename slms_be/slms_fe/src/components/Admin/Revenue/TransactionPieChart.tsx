import React, { useEffect, useState } from 'react';
import { Card, Col, Row, Spin } from 'antd';
import { Pie } from '@ant-design/charts';
import {
    CheckCircleOutlined,
    CloseCircleOutlined,
    ClockCircleOutlined,
} from '@ant-design/icons';
import axiosInstance from '../../../configs/AxiosConfig';

// Trạng thái và hiển thị liên quan
const STATUS_MAP = {
    success: { label: 'Thành công', color: '#52c41a', icon: <CheckCircleOutlined /> },
    failed: { label: 'Thất bại', color: '#ff4d4f', icon: <CloseCircleOutlined /> },
    pending: { label: 'Đang xử lý', color: '#faad14', icon: <ClockCircleOutlined /> },
};

// Biến đổi dữ liệu từ backend
const transformData = (rawData: any) => {
    const filtered = Object.entries(rawData).filter(([key]) =>
        ['success', 'failed', 'pending'].includes(key)
    );

    const data = filtered.map(([key, value]) => ({
        type: STATUS_MAP[key as keyof typeof STATUS_MAP].label,
        value: Number(value),
        color: STATUS_MAP[key as keyof typeof STATUS_MAP].color,
    }));

    const colors = data.map(item => item.color);
    const total = data.reduce((sum, item) => sum + item.value, 0);

    return { data, colors, total };
};

// Component biểu đồ + thẻ thống kê
const TransactionSection = ({
    title,
    data,
    colors,
    total,
    icon,
    gradient,
}: {
    title: string;
    data: any[];
    colors: string[];
    total: number;
    icon: React.ReactNode;
    gradient: string;
}) => {
    const config = {
        statistic: {
            title: { content: '' },
            content: {
                content: `${total}`,
                style: {
                    marginTop: '-10px',
                    fontSize: '24px',
                    fontWeight: 'bold',
                    color: '#1f2937',
                },
            },
        },
        appendPadding: 0,
        data,
        angleField: 'value',
        colorField: 'type',
        radius: 0.8,
        innerRadius: 0.5,
        label: {
            type: 'outer',
            offset: '-30%',
            content: '{value} - {percentage}',
            style: {
                fontSize: 15,
                fill: 'black',
            },
        },
        color: colors,
        interactions: [
            { type: 'element-active' },
            { type: 'element-highlight' },
        ],
        legend: {
            position: 'bottom',
            itemName: {
                style: {
                    fontSize: 14,
                    fontWeight: 500,
                },
            },
        },
        tooltip: {
            formatter: (datum: any) => ({
                name: datum.type,
                value: `${datum.value} giao dịch`,
            }),
        },
    };

    return (
        <Card
            title={
                <div
                    style={{
                        display: 'flex',
                        alignItems: 'center',
                        fontSize: 16,
                        fontWeight: 'bold',
                        color: '#1f2937',
                    }}
                >
                    {title}
                </div>
            }
            style={{
                borderRadius: 16,
                boxShadow: '0 8px 32px rgba(0,0,0,0.1)',
                height: '100%',
            }}
            bodyStyle={{ padding: 24 }}
        >
            <Card
                bodyStyle={{
                    padding: 16,
                    borderRadius: 12,
                    background: gradient,
                    color: '#fff',
                    marginBottom: 24,
                }}
                bordered={false}
            >
                <div style={{ display: 'flex', justifyContent: 'space-between' }}>
                    <div>
                        <div style={{ fontSize: 16, opacity: 0.8 }}>{title}</div>
                        <div style={{ fontSize: 24, fontWeight: 600 }}>{total.toLocaleString()}</div>
                    </div>
                    <div style={{ fontSize: 32, opacity: 0.8 }}>{icon}</div>
                </div>
            </Card>
            <Pie {...config} height={320} />
        </Card>
    );
};

const TransactionPieChart = () => {
    const [loading, setLoading] = useState(false);
    const [depositInfo, setDepositInfo] = useState({ data: [], colors: [], total: 0 });
    const [withdrawInfo, setWithdrawInfo] = useState({ data: [], colors: [], total: 0 });

    const fetchData = async () => {
        setLoading(true);
        try {
            const res = await axiosInstance.get(
                '/admin/adminStatistics/wallet-transaction-status-summary-statistic'
            );
            setDepositInfo(transformData(res.data.deposit));
            setWithdrawInfo(transformData(res.data.withdraw));
        } catch (err) {
            console.error('Lỗi tải pie chart:', err);
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchData();
    }, []);

    return (
        <Spin spinning={loading}>
            <Row gutter={[24, 24]} style={{ marginBottom: 24 }}>
                <Col xs={24} lg={12}>
                    <TransactionSection
                        title="Trạng thái nạp tiền"
                        {...depositInfo}
                        gradient="linear-gradient(0deg, #667eea 100%)"
                        icon={<CheckCircleOutlined />}
                    />
                </Col>
                <Col xs={24} lg={12}>
                    <TransactionSection
                        title="Trạng thái rút tiền"
                        {...withdrawInfo}
                        gradient="linear-gradient(0deg, #11998e 100%)"
                        icon={<CloseCircleOutlined />}
                    />
                </Col>
            </Row>
        </Spin>
    );
};

export default TransactionPieChart;
