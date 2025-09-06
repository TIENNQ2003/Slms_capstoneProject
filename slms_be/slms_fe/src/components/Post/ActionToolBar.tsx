// components/Filter/ActionToolbar.tsx
import { Flex, Typography, Button, Select } from 'antd';
import {
  DownloadOutlined,
  DeleteOutlined,
  AppstoreOutlined,
  BarsOutlined,
  CloudDownloadOutlined,
} from '@ant-design/icons';

const { Text } = Typography;

interface ActionToolbarProps {
  count: number;
  viewMode: 'grid' | 'list';
  onToggleView: () => void;
  onSortChange: (value: 'newest' | 'oldest') => void;
  onDownload: () => void;
  onDelete: () => void;
  onDowloadPost: () => void;
}

export const ActionToolbar = ({
  count,
  viewMode,
  onToggleView,
  onSortChange,
  onDownload,
  onDelete,
  onDowloadPost
}: ActionToolbarProps) => {

  return (
    <Flex
      justify="space-between"
      align="center"
      wrap="wrap"
      gap="middle"
      style={{ margin: '16px 0' }}
    >
      {/* Gộp ResultSummary */}
      <Text strong>
        {/* Có {count} nội dung <br /> */}
        {/* Từ {fromDate} tới {toDate} */}
      </Text>

      <Flex align="center" gap="small">
        {/* <Button icon={<DownloadOutlined />} onClick={onDownload}>
          Tải về tất cả bản ghi
        </Button> */}
        <Button
          style={{ marginLeft: 15 }}
          onClick={onDowloadPost}
          icon={<CloudDownloadOutlined />}
        >
          Tải về
        </Button>
        <Button
          type="dashed"
          icon={<DownloadOutlined />}
          onClick={onDownload}
          style={{ borderRadius: 6 }}
        >
          Tài liệu tính toán hiệu ứng truyền thông
        </Button>


        <Select
          defaultValue="newest"
          onChange={(value) => onSortChange(value)}
          options={[
            { label: 'Tin mới lên đầu', value: 'newest' },
            { label: 'Tin cũ lên đầu', value: 'oldest' },
          ]}
        />
        <Button
          icon={viewMode === 'grid' ? <BarsOutlined /> : <AppstoreOutlined />}
          onClick={onToggleView}
        />
      </Flex>
    </Flex>
  );
};
