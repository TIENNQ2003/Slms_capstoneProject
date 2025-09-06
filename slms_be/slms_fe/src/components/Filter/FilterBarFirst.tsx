import {
  DatePicker,
  Input,
  Select,
  Space,
  Row,
  Col,
  Spin,
  Checkbox,
} from 'antd';
import {
  FacebookOutlined,
  GlobalOutlined,
  SearchOutlined,
  TikTokOutlined,
  YoutubeOutlined,
} from '@ant-design/icons';
import dayjs from 'dayjs';
import { RangePickerProps } from 'antd/es/date-picker';
import { } from './CSS/FilterBarFirst.css';
import { filter } from 'lodash';

type Option = {
  label: string;
  value: string;
};

type FilterBarFirstProps = {
  posts: any[];
  topics: Option[];
  objects: Option[];

  selectedTopics?: string[];
  selectedObjects?: string[];
  selectedSources?: string[];
  sentiments?: string[];
  mediaEffects?: string[];
  mediaCrises?: string[];

  onTopicChange?: (value: string[]) => void;
  onObjectChange?: (value: string[]) => void;
  onSourceChange?: (value: string[]) => void;
  onSentimentsChange?: (values: string[]) => void;
  onMediaEffectsChange?: (values: string[]) => void;
  onMediaCrisesChange?: (values: string[]) => void;

  keyword?: string;
  onKeywordChange?: (value: string) => void;
  onSearch?: () => void;

  dateRange?: [string?, string?];
  onDateRangeChange?: (value: [string, string]) => void;

  onTopicPopupScroll?: (e: React.UIEvent<HTMLDivElement>) => void;
  onObjectPopupScroll?: (e: React.UIEvent<HTMLDivElement>) => void;
  topicsLoading?: boolean;
  objectsLoading?: boolean;
};

export const FilterBarFirst: React.FC<FilterBarFirstProps> = ({
  topics,
  objects,
  selectedTopics,
  selectedObjects,
  selectedSources,
  sentiments,
  mediaEffects,
  mediaCrises,
  onTopicChange,
  onObjectChange,
  onSourceChange,
  onSentimentsChange,
  onMediaEffectsChange,
  onMediaCrisesChange,
  keyword,
  onKeywordChange,
  onSearch,
  dateRange,
  onDateRangeChange,
  onTopicPopupScroll,
  onObjectPopupScroll,
  topicsLoading,
  objectsLoading,
}) => {
  const sourceOptions = [
    { value: '0', label: 'Facebook' },
    { value: '1', label: 'Tiktok' },
    { value: '2', label: 'Youtube' },
    { value: '3', label: 'Website' },
  ];

  const sentimentOptions = [
    { label: 'Tích cực', value: '0', marginRight: 23 },
    { label: 'Tiêu cực', value: '1', marginRight: 8 },
    { label: 'Trung lập', value: '2', marginRight: 0 },
  ];
  const mediaEffectOptions = [
    { label: 'Rất thấp', value: '0', marginRight: 21 },
    { label: 'Thấp', value: '1', marginRight: 28 },
    { label: 'Trung lập', value: '2', marginRight: 0 },
    { label: 'Cao', value: '3', marginRight: 0 },
    { label: 'Rất cao', value: '4', marginRight: 0 },
  ];
  const mediaCrisisOptions = [
    { label: 'Không', value: '0', marginRight: 32 },
    { label: 'Cảnh báo', value: '1', marginRight: 0 },
    { label: 'Rủi ro', value: '2', marginRight: 0 },
  ];

  const getPlatformIcon = (url: string = '') => {
    const normalizedUrl = url.toLowerCase();

    if (
      normalizedUrl.includes('facebook.com') ||
      normalizedUrl.includes('fb.com')
    ) {
      return <FacebookOutlined style={{ color: 'blue', marginRight: 15 }} />;
    }
    if (
      normalizedUrl.includes('youtube.com') ||
      normalizedUrl.includes('youtu.be')
    ) {
      return <YoutubeOutlined style={{ color: 'red', marginRight: 15 }} />;
    }
    if (normalizedUrl.includes('tiktok.com')) {
      return <TikTokOutlined style={{ marginRight: 15 }} />;
    }
    return <GlobalOutlined style={{ marginRight: 15 }} />;
  };

  const handleDateChange: RangePickerProps['onChange'] = (_, dateStrings) => {
    if (onDateRangeChange && dateStrings[0] && dateStrings[1]) {
      onDateRangeChange([dateStrings[0], dateStrings[1]]);
    }
  };
  const objectOptionsWithIcons = objects.map((obj) => ({
    ...obj,
    label: (
      <span>
        {obj.url ? (
          getPlatformIcon(obj.url)
        ) : (
          <GlobalOutlined style={{ marginRight: 15 }} />
        )}
        {obj.label}
      </span>
    ),
  }));
  return (
    <Space direction="vertical" style={{ width: '100%' }} size="middle">
      {/* Row 1 */}
      <Row gutter={[16, 16]}>
        <Col>
          <label style={{ marginRight: 44 }}>Chuyên đề:</label>
          <Select
            mode="multiple"
            placeholder="Lọc theo chuyên đề"
            options={topics}
            value={selectedTopics}
            onChange={onTopicChange}
            style={{ width: 230, marginRight: -10 }}
            allowClear
            showSearch
            filterOption={(input, option) =>
              (option?.label ?? '').toLowerCase().includes(input.toLowerCase())
            }
            onPopupScroll={onTopicPopupScroll}
            notFoundContent={topicsLoading ? <Spin size="small" /> : null}
          />
        </Col>

        <Col>
          <span style={{ marginLeft: 10, marginRight: 20 }}>Ngày đăng</span>
          <DatePicker.RangePicker
            placeholder={['Từ ngày', 'Đến ngày']}
            value={
              dateRange && dateRange[0] && dateRange[1]
                ? [dayjs(dateRange[0]), dayjs(dateRange[1])]
                : null
            }
            onChange={(dates) => {
              if (onDateRangeChange && dates?.[0] && dates?.[1]) {
                onDateRangeChange([
                  dates[0].startOf('day').toISOString(),
                  dates[1].endOf('day').toISOString(),
                ]);
              }
            }}
            format="DD/MM/YYYY"
          />
        </Col>

      </Row>

      {/* Row 2 */}
      <Row gutter={[16, 16]}>
        <Col>
          <label style={{ marginRight: 20 }}>Nguồn thu thập:</label>
          <Select
            mode="multiple"
            placeholder="Lọc theo nguồn thu thập"
            options={objectOptionsWithIcons}
            value={selectedObjects}
            onChange={onObjectChange}
            style={{ width: 220 }}
            allowClear
            showSearch
            filterOption={(input, option) => {
              // Handle both string labels and React element labels
              const labelText =
                typeof option?.label === 'string'
                  ? option.label
                  : option?.label?.props?.children[1] || '';
              return labelText.toLowerCase().includes(input.toLowerCase());
            }}
            onPopupScroll={onObjectPopupScroll}
            notFoundContent={objectsLoading ? <Spin size="small" /> : null}
            optionLabelProp="label"
          />
        </Col>
        <Col>
          <label style={{ marginRight: 17 }}>Trang MXH:</label>
          <Select
            mode="multiple"
            placeholder="Lọc theo MXH"
            options={sourceOptions}
            value={selectedSources || undefined}
            onChange={(value) => onSourceChange?.(value || '')}
            style={{ width: 192, marginRight: 25 }}
            allowClear
          />
        </Col>

        <Col>
          <Input.Search
            style={{ width: '112%', marginLeft: '-5px' }}
            placeholder="Nhập từ khóa để tìm kiếm"
            value={keyword}
            onChange={(e) => onKeywordChange?.(e.target.value)}
            onPressEnter={onSearch}
            allowClear
            enterButton={<SearchOutlined style={{ color: 'white' }} />}
          />
        </Col>
      </Row>

      {/* Row 3: Sentiment */}
      <Row gutter={[16, 16]} style={{ marginBottom: '-10px' }}>
        <Col span={24}>
          <label style={{ fontWeight: '400', marginRight: 52 }}>
            Sắc thái của bài đăng:
          </label>
          <Checkbox.Group
            value={sentiments}
            onChange={(checkedValues) => onSentimentsChange?.(checkedValues)}
          >
            {sentimentOptions.map((opt, index) => (
              <Checkbox
                key={opt.value}
                value={opt.value}
                style={{ marginRight: opt.marginRight }}
              >
                {opt.label}
              </Checkbox>
            ))}
          </Checkbox.Group>
        </Col>
      </Row>

      <Row gutter={[16, 16]} style={{ marginBottom: '-10px' }}>
        <Col span={24}>
          <label style={{ fontWeight: '400', marginRight: 42 }}>
            Hiệu ứng truyền thông:
          </label>
          <Checkbox.Group
            value={mediaEffects}
            onChange={(checkedValues) => onMediaEffectsChange?.(checkedValues)}
          >
            {mediaEffectOptions.map((opt, index) => (
              <Checkbox
                key={opt.value}
                value={opt.value}
                style={{ marginRight: opt.marginRight }}
              >
                {opt.label}
              </Checkbox>
            ))}
          </Checkbox.Group>
        </Col>
      </Row>
      <Row gutter={[16, 16]} style={{ marginBottom: '-10px' }}>
        <Col span={24}>
          <label style={{ fontWeight: '400', marginRight: 16 }}>
            Khủng hoảng truyền thông:
          </label>
          <Checkbox.Group
            value={mediaCrises}
            onChange={(checkedValues) => onMediaCrisesChange?.(checkedValues)}
          >
            {mediaCrisisOptions.map((opt, index) => (
              <Checkbox
                key={opt.value}
                value={opt.value}
                style={{ marginRight: opt.marginRight }}
              >
                {opt.label}
              </Checkbox>
            ))}
          </Checkbox.Group>
        </Col>
      </Row>
    </Space>
  );
};
