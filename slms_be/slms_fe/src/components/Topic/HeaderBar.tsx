import {
  CloudDownloadOutlined,
  CloudUploadOutlined,
  PlusOutlined,
  DeleteOutlined,
} from '@ant-design/icons';
import { Button, Flex, Typography } from 'antd';
import React from 'react';

interface HeaderBarProps {
  onAddNew?: () => void;
  totalRecords: number;
  selectedRowKeys?: React.Key[];
  deleting?: boolean;
  onDeleteTopics?: () => void;
}

export const HeaderBar = ({
  onAddNew,
  totalRecords,
  selectedRowKeys = [],
  deleting = false,
  onDeleteTopics,
}: HeaderBarProps) => {
  return (
    <Flex
      justify="space-between"
      align="center"
      style={{ marginBottom: 16, width: '100%' }}
    >
      <Flex gap={8} align="center">
        <Typography.Title level={4} style={{ margin: 0, marginRight: 16 }}>
          Danh sách ({totalRecords} bản ghi)
        </Typography.Title>

        {selectedRowKeys.length > 0 && (
          <Button
            danger
            icon={<DeleteOutlined />}
            loading={deleting}
            onClick={onDeleteTopics}
          >
            Xóa ({selectedRowKeys.length}) chuyên đề
          </Button>
        )}
      </Flex>
      <Button type="primary" icon={<PlusOutlined />} onClick={onAddNew}>
        Thêm mới
      </Button>
    </Flex>
  );
};
