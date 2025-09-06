import React, { useState, useRef, useEffect, useMemo } from 'react';
import { Button, Space, Table, Input, Checkbox, Popconfirm } from 'antd';
import type { TableProps, InputRef, MenuProps } from 'antd';
import { DeleteOutlined, EditOutlined, EyeOutlined } from '@ant-design/icons';
import type { SortOrder } from 'antd/es/table/interface';

interface TopicDataType {
  id: string;
  name: string;
  userId: string;
  createdDate: string;
  updatedDate: string | null;
  lastCrawlDate: string;
  objectIds: string[];
  keywordsList: Array<{ id: string; keyword: string }>;
  settingsList: Array<{ id: string; crawlTime: string }>;
  searchType: boolean;
}

type ColumnsType<T extends object> = TableProps<T>['columns'];
type TablePagination<T extends object> = NonNullable<
  Exclude<TableProps<T>['pagination'], boolean>
>;
type TablePaginationPosition<T extends object> = NonNullable<
  TablePagination<T>['position']
>[number];

interface PaginationTableProps {
  data?: TopicDataType[];
  loading?: boolean;
  title?: string;
  showPaginationControls?: boolean;
  defaultTopPosition?: TablePaginationPosition<TopicDataType>;
  defaultBottomPosition?: TablePaginationPosition<TopicDataType>;
  onInvite?: (record: TopicDataType) => void;
  onDelete?: (record: TopicDataType) => void;
  onView?: (record: TopicDataType) => void;
  onEdit?: (record: TopicDataType) => void;
  onSearchTermChange?: (searchTerm: string) => void;
  onSearchExecute?: (searchTerm: string) => void;
  currentPage?: number;
  totalCount?: number;
  onPageChange?: (page: number, pageSize?: number) => void;
  pageSize?: number;
  propSelectedRowKeys?: React.Key[];
  propOnSelectedRowKeysChange?: (keys: React.Key[]) => void;
  deletingRowId?: string | null;
}

const PaginationTable: React.FC<PaginationTableProps> = ({
  data = [],
  loading = false,
  defaultBottomPosition = 'bottomRight',
  onInvite,
  onDelete,
  onView,
  onEdit,
  currentPage = 1,
  totalCount = 0,
  onPageChange,
  pageSize = 10,
  propSelectedRowKeys,
  propOnSelectedRowKeysChange,
  deletingRowId,
}) => {
  const [bottom, setBottom] = useState<TablePaginationPosition<TopicDataType>>(
    defaultBottomPosition
  );
  const searchInput = useRef<InputRef>(null);

  const isControlled = typeof propSelectedRowKeys !== 'undefined';
  const [internalSelectedRowKeys, setInternalSelectedRowKeys] = useState<
    React.Key[]
  >([]);
  const selectedRowKeys = isControlled
    ? propSelectedRowKeys!
    : internalSelectedRowKeys;
  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    if (!isControlled) setInternalSelectedRowKeys(newSelectedRowKeys);
    if (propOnSelectedRowKeysChange)
      propOnSelectedRowKeysChange(newSelectedRowKeys);
  };
  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange,
    columnWidth: '3%',
  };

  const columns: ColumnsType<TopicDataType> = useMemo(
    () => [
      {
        title: 'STT',
        key: 'stt',
        width: '5%',
        align: 'center',
        className: 'stt-column',
        render: (_: any, __: TopicDataType, index: number) =>
          (currentPage - 1) * pageSize + index + 1,
      },
      {
        title: 'Tên chuyên đề',
        dataIndex: 'name',
        key: 'name',
        render: (text) => <span>{text}</span>,
        width: '75%',
      },
      {
        title: 'Thao tác',
        key: 'action',
        width: '17%',
        render: (_, record) => (
          <Space
            size="small"
            style={{
              display: 'flex',
              justifyContent: 'center',
              alignItems: 'center',
            }}
          >
            <Button
              type="link"
              icon={<EyeOutlined />}
              onClick={() => onView && onView(record)}
            >
              Xem
            </Button>
            <Button
              type="link"
              icon={<EditOutlined />}
              onClick={() => onEdit && onEdit(record)}
            >
              Sửa
            </Button>
            <Popconfirm
              title="Bạn có chắc chắn muốn xóa chuyên đề này?"
              okText="Xóa"
              okType="danger"
              cancelText="Hủy"
              onConfirm={() => onDelete && onDelete(record)}
            >
              <Button
                type="link"
                icon={<DeleteOutlined />}
                danger
                loading={deletingRowId === record.id}
              >
                Xóa
              </Button>
            </Popconfirm>
          </Space>
        ),
      },
    ],
    [onView, onEdit, onDelete, deletingRowId]
  );

  // Define wrapper function outside useMemo
  const renderHeaderWrapper = (props: any) => {
    return (
      <thead {...props}>
        <tr>
          <th
            key="rowSelection"
            style={{
              textAlign: 'center',
              verticalAlign: 'middle',
              padding: 0,
            }}
          >
            <Checkbox
              onChange={(e) => {
                const newKeys = e.target.checked
                  ? data.map((item) => item.id)
                  : [];
                onSelectChange(newKeys);
              }}
              checked={
                selectedRowKeys.length === data.length && data.length > 0
              }
              indeterminate={
                selectedRowKeys.length > 0 &&
                selectedRowKeys.length < data.length
              }
            />
          </th>
          <th key="stt" style={{ textAlign: 'center' }}>
            STT
          </th>
          <th key="name">Tên chuyên đề</th>
          <th key="action" style={{ textAlign: 'center' }}>
            Thao tác
          </th>
        </tr>
      </thead>
    );
  };

  const components = React.useMemo(() => {
    return {
      header: {
        wrapper: renderHeaderWrapper,
      },
    };
  }, [data, selectedRowKeys]);

  return (
    <div>
      <Table
        rowSelection={rowSelection}
        columns={columns}
        dataSource={data.map((item) => ({ ...item, key: item.id }))}
        loading={loading}
        scroll={{ y: 400 }}
        pagination={useMemo(
          () => ({
            position: [bottom],
            current: currentPage,
            total: totalCount,
            pageSize: pageSize,
            onChange: onPageChange,
            showTotal: (total, range) =>
              `${range[0]}-${range[1]} of ${total} items`,
            showSizeChanger: true,
            pageSizeOptions: ['2', '10', '20', '50', '100'],
          }),
          [bottom, currentPage, totalCount, pageSize, onPageChange]
        )}
        components={components}
        key={totalCount}
      />
    </div>
  );
};

export default PaginationTable;
