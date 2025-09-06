import { useEffect, useState } from 'react';
import { Card, Statistic, Row, Col, message, Typography, Select, Space } from 'antd';
import { BarChart, Bar, XAxis, YAxis, Tooltip as RechartTooltip, ResponsiveContainer, Tooltip } from 'recharts';
import { DatePicker } from 'antd';
import axiosInstance from '../../configs/AxiosConfig';
import { CustomTooltipApi } from './CustomToolTipApi';

const { Title } = Typography;
const FILTER_OPTIONS = [
    { label: '1 giờ', value: '1h' },
    { label: '6 giờ', value: '6h' },
    { label: '12 giờ', value: '12h' },
    { label: '1 ngày', value: '1d' },
    { label: '1 tuần', value: '1w' },
    { label: '1 tháng', value: '1m' },
    { label: 'Tùy chỉnh', value: 'custom' },
];
const ApiKeyUsageStatistic = ({ apiKeyId }: { apiKeyId: string }) => {
    const [loading, setLoading] = useState(true);
    const [statistic, setStatistic] = useState<any>(null);
    const [timeFilter, setTimeFilter] = useState('1d'); // default: 1 ngày
    const [customRange, setCustomRange] = useState<[moment.Moment, moment.Moment] | null>(null);
    useEffect(() => {
        const fetchUsage = async () => {
            try {
                let url = `/ApiKeyUsages/statistic?ApiKeyId=${apiKeyId}&filter=${timeFilter}`;
                if (timeFilter === 'custom' && customRange) {
                    url += `&FromDate=${customRange[0].format('YYYY-MM-DDTHH:mm:ss')}&ToDate=${customRange[1].format('YYYY-MM-DDTHH:mm:ss')}`;
                }

                const res = await axiosInstance.get(url);
                if (res.data?.statusCode === '200') {
                    setStatistic(res.data.data);
                } else {
                    message.error('Có lỗi khi lấy thống kê API');
                }
            } catch (err) {
                message.error('Có lỗ đã xảy ra khi lấy thống kê API');
            } finally {
                setLoading(false);
            }
        };

        fetchUsage();
    }, [apiKeyId, timeFilter, customRange]);

    if (loading) return <p>Đang tải dữ liệu...</p>;
    if (!statistic) return <p>Không có dữ liệu.</p>;

    return (
        <Card title="" style={{ marginTop: 16 }}>
            <Space style={{ marginBottom: 16 }}>
                <Select
                    value={timeFilter}
                    onChange={value => {
                        setTimeFilter(value);
                        if (value !== 'custom') setCustomRange(null);
                    }}
                    options={FILTER_OPTIONS}
                    style={{ width: 200 }}
                />
                {timeFilter === 'custom' && (
                    <DatePicker.RangePicker
                        showTime
                        value={customRange}
                        onChange={(range) => {
                            if (range && range[0] && range[1]) {
                                setCustomRange(range);
                            }
                        }}
                        placeholder={['Ngày bắt đầu', 'Ngày kết thúc']}
                    />
                )}
            </Space>
            <Row gutter={16}>
                <Col span={6}>
                    <Statistic title="Tổng " value={statistic.quotaLimit} />
                </Col>
                <Col span={6}>
                    <Statistic title="Đã sử dụng" value={statistic.totalUsedUnit} />
                </Col>
                <Col span={6}>
                    <Statistic
                        title="Tỉ lệ sử dụng"
                        value={statistic.currentUsagePercent}
                        precision={2}
                        suffix="%"
                    />
                </Col>
                <Col span={6}>
                    <Statistic title="Sử dụng cao nhất trong 1 ngày" value={statistic.peakUsage} />
                </Col>
            </Row>

            {statistic.warningMessage && (
                <div style={{ marginTop: 12, color: 'red', fontWeight: 600 }}>
                    ⚠ {statistic.warningMessage}
                </div>
            )}

            <div style={{ marginTop: 32 }}>
                <Title level={5}>Biểu đồ sử dụng</Title>
                <ResponsiveContainer width="100%" height={300}>
                    <BarChart data={statistic.usages}>
                        <XAxis dataKey="dateTime" />
                        <YAxis />
                        <Tooltip content={<CustomTooltipApi />} />
                        <Bar dataKey="queries" fill="#1890ff" />
                    </BarChart>
                </ResponsiveContainer>
            </div>
        </Card>
    );
};

export default ApiKeyUsageStatistic;
