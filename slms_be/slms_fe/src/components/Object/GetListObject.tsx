import React, {
  useState,
  useRef,
  useEffect,
  forwardRef,
  useImperativeHandle,
} from 'react';
import { Button, Space, Table, Input, message, Modal, Tag } from 'antd';
import type { TableProps, InputRef } from 'antd';
import {
  DeleteOutlined,
  EditOutlined,
  EyeOutlined,
  FacebookOutlined,
  GlobalOutlined,
  SearchOutlined,
  TikTokOutlined,
  YoutubeOutlined,
} from '@ant-design/icons';
import type { ColumnType, FilterDropdownProps } from 'antd/es/table/interface';
import type { SortOrder } from 'antd/es/table/interface';
import axiosInstance from '../../configs/AxiosConfig';
import DetailObject from './DetailObject';
import { ObjectTypeMeta } from '../../types/object/model/ObjectMapping';
import EditObjectForm from './EditObject';

export interface DataType {
  id: string;
  name: string;
  url: string;
  objectPlatform: number;
  type: string;
  createdDate: string;
  isActive: boolean;
}

interface GetListObjectTableProps {
  onRefresh?: () => void;
  onTotalChange?: (total: number) => void;
  onDataChange?: (data: DataType[]) => void;
}

export const ObjectPlatformMeta: Record<
  number,
  { label: string; color: string; icon: React.ReactNode }
> = {
  0: {
    label: 'Facebook',
    color: '#3b5998',
    icon: <FacebookOutlined />,
  },
  1: {
    label: 'TikTok',
    color: '#000000',
    icon: <TikTokOutlined />,
  },
  2: {
    label: 'YouTube',
    color: '#FF0000',
    icon: <YoutubeOutlined />,
  },
  3: {
    label: 'Website',
    color: '#10a37f',
    icon: <GlobalOutlined />,
  },
};

const GetListObjectTable = forwardRef<
  { refresh: () => void },
  GetListObjectTableProps
>(({ onRefresh, onTotalChange, onDataChange }, ref) => {
  const [data, setData] = useState<DataType[]>([]);

  const [loading, setLoading] = useState<boolean>(false);

  const [pagination, setPagination] = useState({
    current: 1,
    pageSize: 10,
    total: 0,
  });

  const [platformFilter, setPlatformFilter] = useState<number[]>([]);

  const [searchText, setSearchText] = useState('');

  const [searchedColumn, setSearchedColumn] = useState('');

  const [isDetailModalVisible, setIsDetailModalVisible] = useState(false);

  const [selectedObjectId, setSelectedObjectId] = useState<string | null>(null);

  const [isEditModalVisible, setIsEditModalVisible] = useState(false);

  const [editingRecord, setEditingRecord] = useState<any>(null);

  const searchInput = useRef<InputRef>(null);

  const fetchData = async (
    pageIndex = 1,
    pageSize = 10,
    platforms: number[] = platformFilter,
    searchNameValue?: string,
    searchUrlValue?: string
  ) => {
    setLoading(true);
    try {
      const platformParams = platforms.map((p) => `platforms=${p}`).join('&');

      const queryParams: string[] = [];

      if (platformParams) queryParams.push(platformParams);
      if (searchNameValue)
        queryParams.push(`searchName=${encodeURIComponent(searchNameValue)}`);
      if (searchUrlValue)
        queryParams.push(`Url=${encodeURIComponent(searchUrlValue)}`);

      const res = await axiosInstance.get(
        `/Objects/Listing?pageIndex=${pageIndex}&pageSize=${pageSize}${
          queryParams.length ? `&${queryParams.join('&')}` : ''
        }`
      );

      setData(res.data.items);

      onDataChange?.(res.data.items);

      setPagination({
        current: res.data.pageIndex,
        pageSize,
        total: res.data.totalCount,
      });

      onTotalChange?.(res.data.totalCount);
    } catch (err) {
      message.error('Đã xảy ra lỗi khi tìm nguồn thu thập');
    } finally {
      setLoading(false);
    }
  };

  const handleDelete = async (id: string) => {
    try {
      await axiosInstance.delete(`/Objects/DeleteObject/${id}`);
      message.success('Xóa nguồn thu thập thành công');
      fetchData(pagination.current, pagination.pageSize);
    } catch (err) {
      message.error('Đã xảy ra lỗi khi xóa nguồn thu thập');
      throw err;
    }
  };

  const showDeleteConfirm = (id: string) => {
    Modal.confirm({
      title: 'Bạn có chắc chắn muốn xóa?',
      content: 'Hành động này không thể hoàn tác.',
      okText: 'Có',
      okType: 'danger',
      cancelText: 'Hủy',
      onOk() {
        handleDelete(id);
      },
      onCancel() {},
    });
  };

  const showDetailModal = (id: string) => {
    setSelectedObjectId(id);
    setIsDetailModalVisible(true);
  };

  const handleDetailModalClose = () => {
    setIsDetailModalVisible(false);
    setSelectedObjectId(null);
  };

  useImperativeHandle(ref, () => ({
    refresh: () => fetchData(pagination.current, pagination.pageSize),
  }));

  const handleEdit = (record: any) => {
    setEditingRecord(record);
    setIsEditModalVisible(true);
  };

  const handleUpdated = () => {
    fetchData(pagination.current);
  };

  useEffect(() => {
    fetchData(pagination.current, pagination.pageSize);
  }, []);

  const handleSearch = (
    selectedKeys: string[],
    confirm: FilterDropdownProps['confirm'],
    dataIndex: keyof DataType
  ) => {
    confirm();
    setSearchText(selectedKeys[0]);
    setSearchedColumn(dataIndex);

    if (dataIndex === 'name') {
      fetchData(
        1,
        pagination.pageSize,
        platformFilter,
        selectedKeys[0],
        undefined
      );
    } else if (dataIndex === 'url') {
      fetchData(
        1,
        pagination.pageSize,
        platformFilter,
        undefined,
        selectedKeys[0]
      );
    }
  };

  const handleReset = (clearFilters: () => void) => {
    clearFilters();
    setSearchText('');
  };

  const getColumnSearchProps = (dataIndex: keyof DataType) => ({
    filterDropdown: ({
      setSelectedKeys,
      selectedKeys,
      confirm,
      clearFilters,
      close,
    }: FilterDropdownProps) => (
      <div style={{ padding: 8 }} onKeyDown={(e) => e.stopPropagation()}>
        <Input
          ref={searchInput}
          placeholder={`Search ${dataIndex}`}
          value={selectedKeys[0]}
          onChange={(e) =>
            setSelectedKeys(e.target.value ? [e.target.value] : [])
          }
          onPressEnter={() =>
            handleSearch(selectedKeys as string[], confirm, dataIndex)
          }
          style={{ marginBottom: 8, display: 'block' }}
        />
        <Space>
          <Button
            type="primary"
            onClick={() =>
              handleSearch(selectedKeys as string[], confirm, dataIndex)
            }
            icon={<SearchOutlined />}
            size="small"
            style={{ width: 90 }}
          >
            Search
          </Button>
          <Button
            onClick={() => clearFilters && handleReset(clearFilters)}
            size="small"
            style={{ width: 90 }}
          >
            Reset
          </Button>
          <Button
            type="link"
            size="small"
            onClick={() => {
              confirm({ closeDropdown: false });
              setSearchText((selectedKeys as string[])[0]);
              setSearchedColumn(dataIndex);
            }}
          >
            Filter
          </Button>
          <Button type="link" size="small" onClick={() => close()}>
            Close
          </Button>
        </Space>
      </div>
    ),
    filterIcon: (filtered: boolean) => (
      <SearchOutlined style={{ color: filtered ? '#1677ff' : undefined }} />
    ),
    onFilter: ((value: any, record: DataType) => {
      return record[dataIndex]
        ?.toString()
        .toLowerCase()
        .includes(value.toString().toLowerCase());
    }) as ColumnType<DataType>['onFilter'],
    onFilterDropdownOpenChange: (visible: boolean) => {
      if (visible) setTimeout(() => searchInput.current?.select(), 100);
    },
    render: (text: any) => text,
  });

  const getSortDropdown = (dataIndex: keyof DataType) => ({
    sorter: (a: DataType, b: DataType) =>
      a[dataIndex].toString().localeCompare(b[dataIndex].toString()),
    sortDirections: ['descend', 'ascend'] as SortOrder[],
    showSorterTooltip: false,
  });

  const columns: TableProps<DataType>['columns'] = [
    {
      title: 'STT',
      key: 'index',
      width: '5%',
      render: (_text, _record, index) =>
        (pagination.current - 1) * pagination.pageSize + index + 1,
    },
    {
      title: 'Tên đối tượng',
      dataIndex: 'name',
      key: 'name',
      ...getColumnSearchProps('name'),
      ...getSortDropdown('name'),
      width: '15%',
    },
    {
      title: 'Đường dẫn',
      dataIndex: 'url',
      key: 'url',
      ...getColumnSearchProps('url'),
      ...getSortDropdown('url'),
      width: '25%',
      render: (url: string) =>
        url ? (
          <a href={url} target="_blank" rel="noopener noreferrer">
            {url}
          </a>
        ) : (
          'Không có'
        ),
    },
    {
      title: 'Nền tảng',
      dataIndex: 'objectPlatform',
      key: 'objectPlatform',
      filters: Object.entries(ObjectPlatformMeta).map(([key, value]) => ({
        text: value.label,
        value: Number(key),
      })),
      filteredValue: platformFilter.length ? platformFilter : null,
      render: (value: number) => {
        const platform = ObjectPlatformMeta[value];
        if (!platform) return 'Không xác định';
        return (
          <Tag color={platform.color} icon={platform.icon}>
            {platform.label}
          </Tag>
        );
      },
      width: '20%',
    },
    {
      title: 'Loại',
      dataIndex: 'type',
      key: 'type',
      render: (value: string) => {
        const meta = ObjectTypeMeta[value];
        return (
          <Tag color={meta?.color || '#dc3545'}>
            {meta?.label || 'Không xác định'}
          </Tag>
        );
      },
      width: '10%',
    },
    {
      title: 'Thao tác',
      key: 'action',
      render: (_, record) => (
        <Space size="middle">
          <Button
            type="text"
            icon={<EyeOutlined style={{ color: '#1890ff' }} />}
            onClick={() => showDetailModal(record.id)}
            style={{ color: '#1890ff' }}
          >
            Xem chi tiết
          </Button>
          <Button
            type="text"
            onClick={() => handleEdit(record)}
            icon={<EditOutlined style={{ color: '#1890ff' }} />}
            style={{ color: '#1890ff' }}
          >
            Sửa
          </Button>
          <Button
            type="text"
            icon={<DeleteOutlined />}
            danger
            onClick={() => showDeleteConfirm(record.id)}
          >
            Xóa
          </Button>
        </Space>
      ),
      width: '15%',
    },
  ];

  return (
    <div>
      <Table
        columns={columns}
        dataSource={data}
        scroll={{ x: 700 }}
        rowKey="id"
        loading={loading}
        pagination={{
          current: pagination.current,
          pageSize: 10,
          total: pagination.total,
        }}
        onChange={(pagination, filters) => {
          const platforms = (filters.objectPlatform || []) as number[];
          setPlatformFilter(platforms);
          fetchData(pagination.current, pagination.pageSize, platforms);
        }}
      />

      <DetailObject
        visible={isDetailModalVisible}
        objectId={selectedObjectId || ''}
        onClose={handleDetailModalClose}
      />

      {editingRecord && (
        <EditObjectForm
          visible={isEditModalVisible}
          record={editingRecord}
          onCancel={() => setIsEditModalVisible(false)}
          onUpdated={handleUpdated}
        />
      )}

      {/* Custom Ant Design Table styles */}
      <style>{`
        /* Header styles - loại bỏ hiệu ứng hover/sort ở header */
        .ant-table-thead > tr > th:hover,
        .ant-table-thead > tr > th.ant-table-column-sort {
          background-color: #fafafa !important;
        }

     .ant-table-thead > tr > th {
  font-size: 15px !important;
}

        .ant-table-thead > tr > th::before {
          display: none !important;
        }

        /* Body styles - loại bỏ hiệu ứng hover ở data rows */
        .ant-table-tbody > tr:hover > td {
          background-color: transparent !important;
        }

        .ant-table-tbody > tr > td {
          background-color: transparent !important;
          font-size: 15px !important
        }

        /* Loại bỏ hiệu ứng khi sort column data */
        .ant-table-tbody > tr > td.ant-table-column-sort {
          background-color: transparent !important;
        }

        /* Loại bỏ border highlight */
        .ant-table-tbody > tr > td::before {
          display: none !important;
        }
          .ant-table-cell span mark {
          background-color: transparent !important;
          color: inherit !important;
          padding: 0 !important;
        }
      `}</style>
    </div>
  );
});

export default GetListObjectTable;
