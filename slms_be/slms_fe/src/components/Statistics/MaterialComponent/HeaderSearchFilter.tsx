import { Select, DatePicker, Button, Space } from 'antd';
import dayjs, { Dayjs } from 'dayjs';
import { useEffect, useMemo, useState } from 'react';
import { SearchOutlined } from '@ant-design/icons';

import './HeaderSearchFilter.css';
import { useTopicsQuery } from '../../../hooks/Topic/useTopic';

const { RangePicker } = DatePicker;

interface HeaderSearchFilterProps {
  onFilterChange: (
    fromDate: string | null,
    toDate: string | null,
    topicId: string | null,
    topicName?: string | null
  ) => void;
}

const quickRanges = [
  { label: 'Hôm qua', value: 'yesterday' },
  { label: 'Hôm kia', value: 'twoDaysAgo' },
  { label: '7 ngày gần đây', value: 'last7Days' },
  { label: '15 ngày gần đây', value: 'last15Days' },
  { label: '30 ngày gần đây', value: 'last30Days' },
];

export default function HeaderSearchFilter({
  onFilterChange,
}: HeaderSearchFilterProps) {
  const today = dayjs();
  const [fromDate, setFromDate] = useState<Dayjs>(
    today.subtract(14, 'day').startOf('day')
  );
  const [toDate, setToDate] = useState<Dayjs>(today.endOf('day'));
  const [selectedRange, setSelectedRange] = useState<string>('last15Days');
  const [selectedTopicId, setSelectedTopicId] = useState<string | undefined>();

  // Gọi API bằng TanStack Query
  const { data: topics = [], isLoading } = useTopicsQuery(fromDate, toDate);

  // Tìm topic mới nhất
  const recentTopics = useMemo(() => {
    return [...topics]
      .sort(
        (a, b) =>
          new Date(b.lastCrawlDate).getTime() -
          new Date(a.lastCrawlDate).getTime()
      )
      .slice(0, 5);
  }, [topics]);

  // Lấy tên chuyên đề theo ID
  const getTopicName = (id: string | null): string | null =>
    topics.find((t) => t.id === id)?.name || null;

  // Trigger filter
  const triggerFilter = (
    from: Dayjs | null,
    to: Dayjs | null,
    topicId: string | undefined
  ) => {
    onFilterChange(
      from ? from.format('YYYY-MM-DD') : null,
      to ? to.format('YYYY-MM-DD') : null,
      topicId || null,
      getTopicName(topicId || null)
    );
  };

  // Chọn nhanh thời gian
  const handleQuickRangeChange = (range: string) => {
    setSelectedRange(range);
    let from: Dayjs, to: Dayjs;

    switch (range) {
      case 'yesterday':
        from = today.subtract(1, 'day').startOf('day');
        to = today.subtract(1, 'day').endOf('day');
        break;
      case 'twoDaysAgo':
        from = today.subtract(2, 'day').startOf('day');
        to = today.subtract(2, 'day').endOf('day');
        break;
      case 'last7Days':
        from = today.subtract(6, 'day').startOf('day');
        to = today.endOf('day');
        break;
      case 'last15Days':
        from = today.subtract(14, 'day').startOf('day');
        to = today.endOf('day');
        break;
      case 'last30Days':
        from = today.subtract(29, 'day').startOf('day');
        to = today.endOf('day');
        break;
      default:
        from = today.startOf('day');
        to = today.endOf('day');
    }

    setFromDate(from);
    setToDate(to);
    triggerFilter(from, to, selectedTopicId);
  };

  const handleCustomDateChange = (
    dates: [Dayjs | null, Dayjs | null] | null
  ) => {
    if (dates && dates[0] && dates[1]) {
      const [from, to] = dates;

      const matchedRange = quickRanges.find((range) => {
        let quickFrom: Dayjs, quickTo: Dayjs;

        switch (range.value) {
          case 'yesterday':
            quickFrom = today.subtract(1, 'day').startOf('day');
            quickTo = today.subtract(1, 'day').endOf('day');
            break;
          case 'twoDaysAgo':
            quickFrom = today.subtract(2, 'day').startOf('day');
            quickTo = today.subtract(2, 'day').endOf('day');
            break;
          case 'last7Days':
            quickFrom = today.subtract(6, 'day').startOf('day');
            quickTo = today.endOf('day');
            break;
          case 'last15Days':
            quickFrom = today.subtract(14, 'day').startOf('day');
            quickTo = today.endOf('day');
            break;
          case 'last30Days':
            quickFrom = today.subtract(29, 'day').startOf('day');
            quickTo = today.endOf('day');
            break;
          default:
            return false;
        }

        return from.isSame(quickFrom, 'day') && to.isSame(quickTo, 'day');
      });

      setSelectedRange(matchedRange?.value ?? '');
      setFromDate(from);
      setToDate(to);
      triggerFilter(from, to, selectedTopicId);
    }
  };

  // Đổi topic
  const handleTopicChange = (value: string | undefined) => {
    const topicId = value || undefined;
    setSelectedTopicId(topicId);
    triggerFilter(fromDate, toDate, topicId);
  };
  // Auto chọn topic mới nhất sau khi load
  useEffect(() => {
    if (topics.length > 0 && !selectedTopicId) {
      const latest = recentTopics[0];
      setSelectedTopicId(latest.id);
      triggerFilter(fromDate, toDate, latest.id);
    }
  }, [topics]);

  return (
    <div className="header-search-filter" style={{}}>
      <div
        style={{ display: 'flex', alignItems: 'center', borderRadius: '16px' }}
      >
        <Space wrap>
          <Select
            placeholder="Chọn chuyên đề"
            style={{ width: 200 }}
            value={selectedTopicId ?? ''}
            onChange={handleTopicChange}
            loading={isLoading}
            allowClear
          >
            <Select.Option value="">Tất cả</Select.Option>
            {topics.map((topic) => (
              <Select.Option key={topic.id} value={topic.id}>
                {topic.name}
              </Select.Option>
            ))}
          </Select>

          <Select
            value={selectedRange}
            placeholder="Chọn nhanh"
            onChange={handleQuickRangeChange}
            style={{ width: 160 }}
          >
            <Select.Option value="">Tùy chọn</Select.Option>
            {quickRanges.map((range) => (
              <Select.Option key={range.value} value={range.value}>
                {range.label}
              </Select.Option>
            ))}
          </Select>

          <RangePicker
            value={fromDate && toDate ? [fromDate, toDate] : null}
            onChange={handleCustomDateChange}
            format="YYYY-MM-DD"
          />

          {/* <Button
            type="primary"
            onClick={() => {
              if (fromDate && toDate) {
                triggerFilter(fromDate, toDate, selectedTopicId);
              }
            }}
          >
            Tìm kiếm <SearchOutlined />
          </Button> */}
        </Space>
      </div>

      {recentTopics.length > 0 && (
        <div className="recent-topics">
          <div style={{ marginBottom: 4, fontWeight: 500 }}>
            Chuyên đề bạn quan tâm gần đây:
          </div>
          <Space wrap>
            {recentTopics.map((topic) => (
              <Button
                key={topic.id}
                type={selectedTopicId === topic.id ? 'primary' : 'default'}
                onClick={() => handleTopicChange(topic.id)}
              >
                {topic.name}
              </Button>
            ))}
          </Space>
        </div>
      )}
    </div>
  );
}
