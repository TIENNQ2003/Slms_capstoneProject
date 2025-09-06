import React, { useEffect, useState, useCallback, useRef } from 'react';
import {
  Button,
  Flex,
  Typography,
  Modal,
  Form,
  Input,
  Space,
  Radio,
  Select,
  Popover,
  Checkbox,
  TimePicker,
  Tooltip,
  Spin,
  message,
} from 'antd';
import { DownOutlined, SearchOutlined } from '@ant-design/icons';
import axiosInstance from '../../configs/AxiosConfig';

interface ObjectItem {
  id: string;
  name: string;
  objectPlatform: number;
  type: string;
  url: string;
  createdDate: string;
  isActive: boolean;
}

interface ObjectShortViewModel {
  id: string;
  name: string;
  objectPlatform: number;
}

interface PlatformDropdownProps {
  platform: string; // e.g. 'tiktok', 'youtube', 'facebook', 'google'
  selectedObjects: ObjectShortViewModel[];
  handleObjectChange: (platform: string, value: ObjectShortViewModel[]) => void;
  renderSelectedTags: (platform: string) => string;
  isViewMode: boolean;
  getFullSelectedTags: (platform: string) => string;
}

const PAGE_SIZE = 10;

// Debounce hook
function useDebounce<T>(value: T, delay: number): T {
  const [debouncedValue, setDebouncedValue] = useState(value);
  useEffect(() => {
    const handler = setTimeout(() => setDebouncedValue(value), delay);
    return () => clearTimeout(handler);
  }, [value, delay]);
  return debouncedValue;
}

export const PlatformDropdown: React.FC<PlatformDropdownProps> = ({
  platform,
  selectedObjects,
  handleObjectChange,
  renderSelectedTags,
  isViewMode,
  getFullSelectedTags,
}) => {
  const getPlatformLabel = (platform: string) =>
    platform === 'google'
      ? 'Các trang báo'
      : platform.charAt(0).toUpperCase() + platform.slice(1);

  if (isViewMode) {
    const label = getPlatformLabel(platform);
    return (
      <Form.Item label={label} style={{ marginBottom: 16 }}>
        <Tooltip title={getFullSelectedTags(platform)}>
          <Input
            readOnly={true}
            placeholder=""
            value={renderSelectedTags(platform)}
            style={{
              width: '300px',
              background: '#fff',
              color: '#222',
              fontWeight: 500,
              opacity: 1,
              WebkitTextFillColor: '#222',
            }}
            className="topic-detail-picker"
            disabled={true}
            tabIndex={-1}
            aria-disabled={true}
          />
        </Tooltip>
      </Form.Item>
    );
  }

  // --- Các hook và logic fetch/search object chỉ khai báo khi !isViewMode ---
  const [searchTerm, setSearchTerm] = React.useState('');
  const debouncedSearchTerm = useDebounce(searchTerm, 400);
  const [popoverVisible, setPopoverVisible] = React.useState(false);
  const [items, setItems] = React.useState<ObjectItem[]>([]);
  const [pageIndex, setPageIndex] = React.useState(1);
  const [totalPages, setTotalPages] = React.useState(1);
  const [isLoading, setIsLoading] = React.useState(false);
  const [hasMore, setHasMore] = React.useState(true);
  const listRef = React.useRef<HTMLDivElement>(null);
  const loadingRef = React.useRef(false); // avoid multiple fetches
  const [selectedObjectsDetail, setSelectedObjectsDetail] = React.useState<
    { id: string; name: string }[]
  >([]);

  // Map platform string to objectPlatform number
  const platformMap: Record<string, number> = {
    facebook: 0,
    tiktok: 1,
    youtube: 2,
    google: 3,
  };

  const fetchObjects = React.useCallback(
    async (reset = false) => {
      if (loadingRef.current) return;
      setIsLoading(true);
      loadingRef.current = true;
      try {
        const res = await axiosInstance.get('/Objects/Listing', {
          params: {
            pageIndex: reset ? 1 : pageIndex,
            pageSize: PAGE_SIZE,
            platforms: platformMap[platform],
            searchName: debouncedSearchTerm || undefined,
          },
        });
        const data = res.data;
        if (reset) {
          setItems(data.items);
        } else {
          setItems((prev) => [...prev, ...data.items]);
        }
        setPageIndex(data.pageIndex + 1);
        setTotalPages(data.totalPages);
        setHasMore(data.pageIndex < data.totalPages);
        setSelectedObjectsDetail((prev) => {
          const newDetails = [...prev];
          data.items.forEach((item: ObjectItem) => {
            if (
              selectedObjects.some((o) => o.id === item.id) &&
              !prev.some((o) => o.id === item.id)
            ) {
              newDetails.push({ id: item.id, name: item.name });
            }
          });
          return newDetails.filter((o) =>
            selectedObjects.some((o) => o.id === o.id)
          );
        });
      } catch (err) {
        // handle error
        message.error('Đã xảy ra lỗi khi lấy nguồn thu thập');
      } finally {
        setIsLoading(false);
        loadingRef.current = false;
      }
    },
    [platform, pageIndex, debouncedSearchTerm, selectedObjects]
  );

  React.useEffect(() => {
    setPageIndex(1);
    setTotalPages(1);
    setHasMore(true);
    setItems([]);
    setIsLoading(true);
    fetchObjects(true);
  }, [platform, debouncedSearchTerm]);

  const handleScroll = (e: React.UIEvent<HTMLDivElement>) => {
    const { scrollTop, scrollHeight, clientHeight } = e.currentTarget;
    if (scrollHeight - scrollTop - clientHeight < 40 && !isLoading && hasMore) {
      fetchObjects();
    }
  };

  const handleCheck = (checked: boolean, option: ObjectItem) => {
    let newSelected: ObjectShortViewModel[];
    if (checked) {
      newSelected = [
        ...selectedObjects,
        {
          id: option.id,
          name: option.name,
          objectPlatform: option.objectPlatform,
        },
      ];
    } else {
      newSelected = selectedObjects.filter((val) => val.id !== option.id);
    }
    handleObjectChange(platform, newSelected);
    setSelectedObjectsDetail((prev) => {
      if (checked) {
        if (!prev.some((o) => o.id === option.id)) {
          return [...prev, { id: option.id, name: option.name }];
        }
        return prev;
      } else {
        return prev.filter((o) => o.id !== option.id);
      }
    });
  };

  const renderSelectedTagsFixed = () => {
    const selected = selectedObjectsDetail.filter((o) =>
      selectedObjects.some((o) => o.id === o.id)
    );
    if (selected.length === 0) return '';
    if (selected.length <= 2) {
      return selected.map((o) => o.name).join(', ');
    }
    return `${selected[0].name}, ${selected[1].name} +${
      selected.length - 2
    } nguồn khác`;
  };

  const getFullSelectedTagsFixed = () => {
    const selected = selectedObjectsDetail.filter((o) =>
      selectedObjects.some((o) => o.id === o.id)
    );
    if (selected.length === 0) return '';
    return selected.map((o) => o.name).join(', ');
  };

  const dropdownContent = () => (
    <div style={{ width: '300px', padding: 0 }}>
      <Input
        placeholder="Tìm kiếm"
        value={searchTerm}
        onChange={(e) => setSearchTerm(e.target.value)}
        prefix={<SearchOutlined style={{ marginRight: 8 }} />}
        style={{
          marginBottom: 0,
          borderRadius: 0,
          borderTop: 0,
          borderLeft: 0,
          borderRight: 0,
        }}
        disabled={isViewMode}
      />
      <div
        ref={listRef}
        style={{
          maxHeight: '140px',
          minHeight: '40px',
          overflowY: 'auto',
          padding: '8px 0 8px 0',
          border: '1px solid #f0f0f0',
        }}
        onScroll={handleScroll}
      >
        {items.length === 0 && !isLoading ? (
          <div style={{ padding: '8px', textAlign: 'center' }}>
            Không có dữ liệu
          </div>
        ) : (
          items.map((option) => {
            const checked = selectedObjects.some((o) => o.id === option.id);
            return (
              <div
                key={option.id}
                style={{ padding: '4px 8px', marginBottom: 4 }}
              >
                <Flex align="center">
                  <Checkbox
                    value={option.id}
                    checked={checked}
                    onChange={(e) => {
                      let newSelected: ObjectShortViewModel[];
                      if (e.target.checked) {
                        newSelected = [
                          ...selectedObjects,
                          {
                            id: option.id,
                            name: option.name,
                            objectPlatform: option.objectPlatform,
                          },
                        ];
                      } else {
                        newSelected = selectedObjects.filter(
                          (o) => o.id !== option.id
                        );
                      }
                      handleObjectChange(platform, newSelected);
                    }}
                    disabled={isViewMode}
                  >
                    <span
                      style={{
                        whiteSpace: 'nowrap',
                        overflow: 'hidden',
                        textOverflow: 'ellipsis',
                        flex: 1,
                      }}
                    >
                      {option.name}
                    </span>
                  </Checkbox>
                </Flex>
              </div>
            );
          })
        )}
        {isLoading && (
          <div style={{ padding: '8px', textAlign: 'center' }}>
            <Spin size="small" /> Đang tải...
          </div>
        )}
      </div>
    </div>
  );

  return (
    <Form.Item label={getPlatformLabel(platform)} style={{ marginBottom: 16 }}>
      <Popover
        open={popoverVisible}
        onOpenChange={setPopoverVisible}
        trigger={['click']}
        placement="bottomLeft"
        overlayInnerStyle={{ padding: 0 }}
        arrow={false}
        content={dropdownContent()}
        destroyTooltipOnHide={true}
      >
        <Tooltip title={getFullSelectedTags(platform)}>
          <Input
            readOnly={true}
            placeholder={`Chọn đối tượng ${getPlatformLabel(platform)}`}
            value={renderSelectedTags(platform)}
            onClick={() => setPopoverVisible(true)}
            suffix={<DownOutlined style={{ color: '#999' }} />}
            style={{ width: '300px', cursor: 'pointer' }}
            tabIndex={0}
            aria-disabled={false}
          />
        </Tooltip>
      </Popover>
    </Form.Item>
  );
};
