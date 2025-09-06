import React, { useEffect, useState, useRef } from 'react';
import { Line } from '@ant-design/charts';
import { Card, Spin, Row, Col, Typography, Badge, DatePicker } from 'antd';
import axiosInstance from '../../../configs/AxiosConfig';
import signalRService from '../../../services/signalrService';
import dayjs from 'dayjs';
import { ExclamationCircleOutlined, FallOutlined, LineChartOutlined, RiseOutlined } from '@ant-design/icons';

const { Text, Title } = Typography;
const { RangePicker } = DatePicker;

const SystemBalanceHistoryChart: React.FC = () => {
    const [data, setData] = useState<any[]>([]);
    const [loading, setLoading] = useState(false);
    const [isRealtime, setIsRealtime] = useState(false);
    const [isFiltering, setIsFiltering] = useState(false);
    const chartRef = useRef<any>(null);

    const calculateStats = () => {
        if (data.length < 2) return { change: 0, changePercent: 0, trend: 'stable' };

        const latest = data[data.length - 1]?.balance || 0;
        const previous = data[data.length - 2]?.balance || 0;
        const change = latest - previous;
        const changePercent = previous !== 0 ? (change / previous) * 100 : 0;
        const trend = change > 0 ? 'up' : change < 0 ? 'down' : 'stable';

        return { change, changePercent, trend, latest };
    };

    const stats = calculateStats();

    const fetchData = async (fromDate?: string, toDate?: string) => {
        setLoading(true);
        try {
            const res = await axiosInstance.get('/admin/adminStatistics/wallet-total-balance-history-statistic', {
                params: { fromDate, toDate },
            });
            const chartData = res.data.map((item: any) => ({
                date: item.snapshotDate,
                balance: item.totalBalance,
            }));
            const latest = chartData.slice(-50);
            setData(latest);
        } catch (err) {
            console.error('Lỗi khi load lịch sử số dư:', err);
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchData();

        const unsubscribe = signalRService.subscribe('SystemBalanceUpdated', (message: any) => {
            if (isFiltering) return;
            setIsRealtime(true);
            setTimeout(() => setIsRealtime(false), 2000);

            const newPoint = {
                date: message.snapshotDate,
                balance: message.totalBalance,
            };

            setData(prev => {
                const exists = prev.some(p => p.date === newPoint.date);
                if (exists) return prev;

                const updated = [...prev, newPoint].slice(-50);
                chartRef.current?.changeData(updated);
                return updated;
            });
        });

        return () => {
            unsubscribe();
        };
    }, [isFiltering]);

    const config = {
        data,
        xField: 'date',
        yField: 'balance',
        smooth: true,
        height: 380,
        padding: [20, 20, 50, 100],
        xAxis: {
            type: 'time',
            tickCount: 8,
            label: {
                formatter: (text: string) => dayjs(text).format('DD/MM'),
                style: {
                    fill: '#595959',
                    fontSize: 11,
                    fontFamily: 'SF Mono, Monaco, Consolas, monospace',
                },
            },
        },
        yAxis: {
            label: {
                formatter: (text: string) => {
                    const value = parseFloat(text);
                    return value.toLocaleString() + ' VNĐ';
                },
                style: {
                    fill: '#595959',
                    fontSize: 11,
                    fontFamily: 'SF Mono, Monaco, Consolas, monospace',
                },
            },
        },
        line: {
            style: {
                stroke: stats.trend === 'up' ? '#00c853' : stats.trend === 'down' ? '#ff1744' : '#1890ff',
                lineWidth: 2,
            },
        },
        area: {
            style: {
                fill:
                    stats.trend === 'up'
                        ? 'l(270) 0:#00c853 1:rgba(0,200,83,0.1)'
                        : stats.trend === 'down'
                            ? 'l(270) 0:#ff1744 1:rgba(255,23,68,0.1)'
                            : 'l(270) 0:#1890ff 1:rgba(24,144,255,0.1)',
            },
        },
        tooltip: {
            formatter: (datum: any) => ({
                name: dayjs(datum.date).format('DD/MM HH:mm:ss'),
                value: `${datum.balance.toLocaleString()} VND`,
            }),
        },
        onReady: (plot: any) => {
            chartRef.current = plot;
        },
    };

    return (
        <div style={{ background: '#ffffff', padding: '0px' }}>
            <Spin spinning={loading}>
                <Card
                    style={{
                        background: '#ffffff',
                        borderRadius: 12,
                        border: '1px solid #f0f0f0',
                        boxShadow: '0 4px 16px rgba(0,0,0,0.05)',
                        marginBottom: 24,
                    }}
                >
                    <Row justify="space-between" align="middle" style={{ marginBottom: 16 }}>
                        <Col>
                            <div style={{ display: 'flex', alignItems: 'center', gap: 12 }}>
                                <LineChartOutlined style={{ fontSize: 20, color: '#1890ff' }} />
                                <Title level={4} style={{ margin: 0, color: '#1f1f1f', fontWeight: 600 }}>
                                    Lịch sử số dư hệ thống &nbsp;
                                    <ExclamationCircleOutlined style={{ fontSize: 13 }} />
                                </Title>
                            </div>
                        </Col>
                        <Col>
                            <RangePicker
                                format="DD/MM/YYYY"
                                onChange={(dates) => {
                                    if (!dates) {
                                        setIsFiltering(false);
                                        fetchData();
                                        return;
                                    }
                                    const [start, end] = dates;
                                    setIsFiltering(true);
                                    fetchData(start.startOf('day').toISOString(), end.endOf('day').toISOString());
                                }}
                            />
                        </Col>
                    </Row>

                    <Row gutter={24} style={{ marginBottom: 16 }}>
                        <Col span={8}>
                            <div style={{ textAlign: 'center' }}>
                                <Text type="secondary" style={{ fontSize: 12 }}>DOANH THU HIỆN TẠI</Text>
                                <div style={{ fontSize: 18, fontWeight: 600 }}>{stats.latest?.toLocaleString() || '0'} VND</div>
                            </div>
                        </Col>
                        <Col span={8}>
                            <div style={{ textAlign: 'center' }}>
                                <Text type="secondary" style={{ fontSize: 12 }}>THAY ĐỔI</Text>
                                <div>
                                    {stats.trend === 'up' && <RiseOutlined style={{ color: '#52c41a', marginRight: 4 }} />}
                                    {stats.trend === 'down' && <FallOutlined style={{ color: '#ff4d4f', marginRight: 4 }} />}
                                    <Text style={{ color: stats.trend === 'up' ? '#52c41a' : stats.trend === 'down' ? '#ff4d4f' : '#000' }}>
                                        {stats.change >= 0 ? '+' : ''}{stats.change.toLocaleString()}
                                    </Text>
                                </div>
                            </div>
                        </Col>
                        <Col span={8}>
                            <div style={{ textAlign: 'center' }}>
                                <Text type="secondary" style={{ fontSize: 12 }}>% THAY ĐỔI</Text>
                                <div>
                                    <Text style={{ color: stats.trend === 'up' ? '#52c41a' : stats.trend === 'down' ? '#ff4d4f' : '#000' }}>
                                        {stats.changePercent >= 0 ? '+' : ''}{stats.changePercent.toFixed(2)}%
                                    </Text>
                                </div>
                            </div>
                        </Col>
                    </Row>

                    <Line {...config} />

                    <Row justify="space-between" style={{ marginTop: 16 }}>
                        <Col>
                            <Text type="secondary" style={{ fontSize: 11 }}>Hiển thị 50 điểm dữ liệu gần nhất</Text>
                        </Col>
                        <Col>
                            <Text type="secondary" style={{ fontSize: 11 }}>
                                {isFiltering ? 'Đang lọc theo ngày' : 'Tự động cập nhật mỗi 5 phút'}
                            </Text>
                        </Col>
                    </Row>
                </Card>
            </Spin>
        </div>
    );
};

export default SystemBalanceHistoryChart;
