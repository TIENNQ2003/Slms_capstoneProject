import React, { useEffect, useState } from 'react';
import { Card, Row, Col, Select, DatePicker, Spin, Statistic, Button, Space } from 'antd';
import { WalletOutlined, DollarOutlined, LineChartOutlined, ReloadOutlined, ExclamationCircleOutlined } from '@ant-design/icons';
import dayjs from 'dayjs';
import axiosInstance from '../../configs/AxiosConfig';
import { GroupByOption } from '../../components/Admin/Revenue/GroupByOption';
import RevenueLineChart from '../../components/Admin/Revenue/RevenueLineChart';
import TransactionPieChart from '../../components/Admin/Revenue/TransactionPieChart';
import TransactionTable from '../../components/Admin/Revenue/TransactionTable';
import SystemBalanceHistoryChart from '../../components/Admin/Revenue/SystemBalanceHistoryChart';

const RevenueManagement: React.FC = () => {
    const [summary, setSummary] = useState<any>(null);
    const [revenueData, setRevenueData] = useState<any[]>([]);
    const [loading, setLoading] = useState(false);

    const [groupBy, setGroupBy] = useState<GroupByOption>(GroupByOption.Monthly);
    const [dateRange, setDateRange] = useState<[dayjs.Dayjs, dayjs.Dayjs]>([
        dayjs().subtract(1, 'month'),
        dayjs(),
    ]);

    const fetchAll = async () => {
        setLoading(true);
        try {
            const [summaryRes, revenueRes] = await Promise.all([
                axiosInstance.get('/admin/AdminStatistics/wallet-summary-statistic'),
                axiosInstance.get('/admin/adminStatistics/wallet-revenue-overtime-statistic', {
                    params: {
                        groupBy,
                        fromDate: dateRange[0].toISOString(),
                        toDate: dateRange[1].toISOString(),
                    },
                }),
            ]);

            setSummary(summaryRes.data);
            setRevenueData(revenueRes.data);
        } catch (err) {
            console.error('Đã xảy ra lỗi khi tìm thống kê:', err);
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchAll();
    }, [groupBy, dateRange]);

    return (
        <div
            className="p-6"
            style={{
                marginLeft: 10,
                minHeight: '100vh'
            }}
        >
            <div style={{ marginBottom: 24 }}>
                <h1 style={{
                    color: 'black',
                    fontSize: 32,
                    textAlign: 'center',
                    margin: 0,
                }}>
                    Quản lý Doanh thu
                </h1>
            </div>

            <Spin spinning={loading}>
                {/* Summary Cards */}
                <Row gutter={[24, 24]} style={{ marginBottom: 32 }}>
                    <Col xs={24} sm={8}>
                        <Card
                            bordered={false}
                            style={{
                                borderRadius: 16,
                                boxShadow: '0 8px 32px rgba(0,0,0,0.1)',
                                background: '#667eea',
                                color: 'white'
                            }}
                            bodyStyle={{ padding: 24 }}
                        >
                            <Statistic
                                title={<span style={{ color: 'rgba(255,255,255,0.8)', fontSize: 16 }}>Tổng số ví &nbsp;
                                    <ExclamationCircleOutlined style={{ fontSize: 13 }} title='Số lượng ví của toàn hệ thống' />
                                </span>}
                                value={summary?.totalWallets ?? 0}
                                prefix={<WalletOutlined style={{ color: '#fff' }} />}
                                valueStyle={{ color: '#fff', fontSize: 32, fontWeight: 'bold' }}
                            />
                        </Card>
                    </Col>
                    <Col xs={24} sm={8}>
                        <Card
                            bordered={false}
                            style={{
                                borderRadius: 16,
                                boxShadow: '0 8px 32px rgba(0,0,0,0.1)',
                                background: '#11998e',
                                color: 'white'
                            }}
                            bodyStyle={{ padding: 24 }}
                        >
                            <Statistic
                                title={<span style={{ color: 'rgba(255,255,255,0.8)', fontSize: 16 }}>Ví đang hoạt động&nbsp;
                                    <ExclamationCircleOutlined style={{ fontSize: 13 }} title='Số lượng ví xảy ra giao dịch trong vòng 30 phút gần đây' />
                                </span>}
                                value={summary?.activeWallets ?? 0}
                                prefix={<LineChartOutlined style={{ color: '#fff' }} />}
                                valueStyle={{ color: '#fff', fontSize: 32, fontWeight: 'bold' }}
                            />
                        </Card>
                    </Col>
                    <Col xs={24} sm={8}>
                        <Card
                            bordered={false}
                            style={{
                                borderRadius: 16,
                                boxShadow: '0 8px 32px rgba(0,0,0,0.1)',
                                background: 'rgb(234 132 98)',
                                color: 'white'
                            }}
                            bodyStyle={{ padding: 24 }}
                        >
                            <Statistic
                                title={<span style={{ color: 'rgba(255,255,255,0.9)', fontSize: 16 }}>Tổng số dư&nbsp;
                                    <ExclamationCircleOutlined style={{ fontSize: 13 }} title='Tổng số dư từ các ví' />
                                </span>}
                                value={summary?.totalBalance ?? 0}
                                suffix={<span style={{ fontSize: 16, color: 'rgba(255,255,255,0.8)' }}>VND</span>}
                                valueStyle={{ color: '#fff', fontSize: 28, fontWeight: 'bold' }}
                            />
                        </Card>
                    </Col>
                </Row>

                {/* Revenue Chart */}
                <SystemBalanceHistoryChart />

                {/* Pie Charts */}
                <div style={{ marginTop: '20px' }}>
                    <TransactionPieChart />
                </div>

                <Card
                    className="mt-6"
                    title={
                        <div style={{
                            display: 'flex',
                            alignItems: 'center',
                            fontSize: 20,
                            fontWeight: 'bold',
                            color: '#1f2937',
                        }}>
                            <span>Doanh thu theo thời gian&nbsp;
                                <ExclamationCircleOutlined style={{ fontSize: 16 }} title='Thống kê tổng doanh thu theo ngày/tháng/tuần/quý' />
                            </span>
                        </div>
                    }
                    style={{
                        borderRadius: 16,
                        boxShadow: '0 8px 32px rgba(0,0,0,0.1)',
                        marginBottom: 24
                    }}
                    bodyStyle={{ padding: 0 }}
                    extra={
                        <Button
                            type="primary"
                            icon={<ReloadOutlined />}
                            onClick={fetchAll}
                            style={{ borderRadius: 8 }}
                            loading={loading}
                        >
                            Làm mới
                        </Button>
                    }
                >
                    <Row gutter={16} align="middle" style={{ marginBottom: 24 }}>
                        <Col>
                            <Space style={{ marginLeft: '25px' }}>
                                <span style={{ fontWeight: 500, color: '#6b7280' }}>Nhóm theo:</span>
                                <Select
                                    value={groupBy}
                                    onChange={val => setGroupBy(val as GroupByOption)}
                                    style={{ width: 150 }}
                                    size="large"
                                >
                                    <Select.Option value={GroupByOption.Daily}>📅 Theo ngày</Select.Option>
                                    <Select.Option value={GroupByOption.Weekly}>📊 Theo tuần</Select.Option>
                                    <Select.Option value={GroupByOption.Monthly}>📈 Theo tháng</Select.Option>
                                    <Select.Option value={GroupByOption.Quarterly}>📋 Theo quý</Select.Option>
                                </Select>
                            </Space>
                        </Col>
                        <Col>
                            <Space>
                                <span style={{ fontWeight: 500, color: '#6b7280' }}>Khoảng thời gian:</span>
                                <DatePicker.RangePicker
                                    value={dateRange}
                                    onChange={val => setDateRange(val!)}
                                    size="large"
                                    style={{ borderRadius: 8 }}
                                />
                            </Space>
                        </Col>
                    </Row>
                    <div style={{
                        borderRadius: 12,
                        padding: 16
                    }}>
                        <RevenueLineChart data={revenueData} />
                    </div>
                </Card>


                {/* Transaction Table */}
                <Card
                    extra={
                        <Button
                            type="primary"
                            icon={<ReloadOutlined />}
                            onClick={fetchAll}
                            style={{ borderRadius: 8 }}
                            loading={loading}
                        >
                            Làm mới
                        </Button>
                    }
                    title={
                        <div style={{
                            display: 'flex',
                            alignItems: 'center',
                            fontSize: 20,
                            fontWeight: 'bold',
                            color: '#1f2937',
                        }}>
                            <span>Danh sách giao dịch &nbsp;
                                <ExclamationCircleOutlined style={{ fontSize: 16 }} title='Thống kê các giao dịch đã xảy ra' />
                            </span>
                        </div>
                    }
                    style={{
                        borderRadius: 16,
                        boxShadow: '0 8px 32px rgba(0,0,0,0.1)',
                        marginTop: 24,
                        marginBottom: 30
                    }}
                    bodyStyle={{ padding: 24 }}
                >
                    <TransactionTable />
                </Card>
            </Spin>
        </div>
    );
};

export default RevenueManagement;