import {
  SearchOutlined,
  UserOutlined,
  EditOutlined,
  DeleteOutlined,
  ReloadOutlined,
} from '@ant-design/icons';
import {
  Button,
  Flex,
  Input,
  Modal,
  Pagination,
  Space,
  Table,
  Tag,
  Typography,
  message,
} from 'antd';
import { ColumnsType } from 'antd/es/table';
import { useEffect, useState } from 'react';
import axiosInstance from '../../configs/AxiosConfig';
import { UserCreate } from '../../components/Admin/UserManagement/UserCreate';
import { UserEdit } from '../../components/Admin/UserManagement/UserEdit';

interface UserViewModel {
  id: string;
  email: string;
  phone: string;
  fullName: string;
  address: string;
  createdDate: string;
  isActive: boolean;
  stt?: number;
}

const { Title } = Typography;

const UserManagement: React.FC = () => {
  const [data, setData] = useState<UserViewModel[]>([]);
  const [loading, setLoading] = useState(false);
  const [pageIndex, setPageIndex] = useState(1);
  const [pageSize, setPageSize] = useState(10);
  const [totalItems, setTotalItems] = useState(0);
  const [searchKeyword, setSearchKeyword] = useState('');
  const [deletingId, setDeletingId] = useState<string | null>(null);

  // state modal
  const [openCreate, setOpenCreate] = useState(false);
  const [openEdit, setOpenEdit] = useState(false);
  const [editData, setEditData] = useState<UserViewModel | null>(null);

  const fetchUsers = async () => {
    try {
      setLoading(true);
      const res = await axiosInstance.get('/Users/Listing', {
        params: {
          pageIndex,
          pageSize,
          searchName: searchKeyword,
        },
      });
      const items = res.data.items || [];
      setData(
        items.map((user: UserViewModel, idx: number) => ({
          ...user,
          stt: (pageIndex - 1) * pageSize + idx + 1,
        }))
      );
      setTotalItems(res.data.totalCount || 0);
    } catch {
      message.error('Có lỗi đã xảy ra khi lấy người dùng');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchUsers();
  }, [pageIndex, pageSize, searchKeyword]);

  const handleDelete = (record: UserViewModel) => {
    Modal.confirm({
      title: 'Xác nhận xóa người dùng?',
      content: `Bạn có chắc muốn xóa ${record.fullName}?`,
      okText: 'Xóa',
      cancelText: 'Hủy',
      onOk: async () => {
        try {
          setDeletingId(record.id);
          await axiosInstance.delete(`/Users/DeleteUser/${record.id}`);
          message.success('Xóa người dùng thành công');
          fetchUsers();
        } catch {
          message.error('Có lỗi đã xảy ra khi xóa người dùng');
        } finally {
          setDeletingId(null);
        }
      },
    });
  };

  const openEditModal = (record: UserViewModel) => {
    setEditData(record);
    setOpenEdit(true);
  };

  const columns: ColumnsType<UserViewModel> = [
    { title: 'STT', dataIndex: 'stt', key: 'stt', width: 60, align: 'center' },
    { title: 'Họ tên', dataIndex: 'fullName', key: 'fullName' },
    { title: 'Email', dataIndex: 'email', key: 'email' },
    { title: 'Số điện thoại', dataIndex: 'phone', key: 'phone' },
    {
      title: 'Ngày tạo',
      dataIndex: 'createdDate',
      key: 'createdDate',
      render: (val: string) =>
        new Date(val).toLocaleString('vi-VN', {
          day: '2-digit',
          month: '2-digit',
          year: 'numeric',
          hour: '2-digit',
          minute: '2-digit',
        }),
    },
    {
      title: 'Trạng thái',
      dataIndex: 'isActive',
      key: 'isActive',
      render: (v: boolean) =>
        v ? (
          <Tag color="green">Đang hoạt động</Tag>
        ) : (
          <Tag color="red">Ngừng hoạt động</Tag>
        ),
    },
    {
      title: 'Thao tác',
      key: 'action',
      render: (_, rec) => (
        <Flex gap={8}>
          <Button
            type="link"
            icon={<EditOutlined />}
            onClick={() => openEditModal(rec)}
          >
            Cập nhật
          </Button>
          <Button
            type="link"
            danger
            icon={<DeleteOutlined />}
            loading={deletingId === rec.id}
            onClick={() => handleDelete(rec)}
          >
            Xóa
          </Button>
          {rec.isActive && (
            <Button
              type="link"
              icon={<ReloadOutlined />}
              onClick={() => {
                Modal.confirm({
                  title: 'Xác nhận cấp lại mật khẩu?',
                  content: `Bạn có chắc muốn cấp lại mật khẩu cho ${rec.fullName}?`,
                  okText: 'Cấp',
                  cancelText: 'Hủy',
                  onOk: async () => {
                    try {
                      const res = await axiosInstance.post(
                        '/Users/ResetPassword',
                        {
                          id: rec.id,
                        }
                      );
                      message.success(res.data.message || 'Đã gửi email');
                    } catch {
                      message.error('Thất bại');
                    }
                  },
                });
              }}
            >
              Cấp lại mật khẩu
            </Button>
          )}
        </Flex>
      ),
    },
  ];

  return (
    <div style={{ background: '#fff', padding: 24, borderRadius: 8 }}>
      <Space direction="vertical" style={{ width: '100%' }} size="middle">
        <Flex align="center" gap={8}>
          <UserOutlined style={{ fontSize: 24 }} />
          <Title level={4} style={{ margin: 0 }}>
            Quản lý người dùng
          </Title>
        </Flex>

        <Flex justify="space-between" gap={8}>
          <Flex gap={8}>
            <Input
              placeholder="Tìm kiếm theo tên"
              allowClear
              prefix={<SearchOutlined />}
              value={searchKeyword}
              onChange={(e) => {
                setSearchKeyword(e.target.value);
                setPageIndex(1);
              }}
              style={{ width: 240 }}
            />
            {/* <Select
              value={isActiveFilter}
              onChange={(v) => {
                setIsActiveFilter(v);
                setPageIndex(1);
              }}
              style={{ width: 180 }}
              options={[
                { label: 'Tất cả trạng thái', value: 'all' },
                { label: 'Đang hoạt động', value: 'true' },
                { label: 'Ngừng hoạt động', value: 'false' },
              ]}
            /> */}
          </Flex>
          <Button type="primary" onClick={() => setOpenCreate(true)}>
            Thêm người dùng
          </Button>
        </Flex>

        <Table
          dataSource={data}
          columns={columns}
          rowKey="id"
          loading={loading}
          pagination={false}
        />
        <Flex justify="end">
          <Pagination
            current={pageIndex}
            pageSize={pageSize}
            total={totalItems}
            showSizeChanger
            onChange={(p, sz) => {
              setPageIndex(p);
              setPageSize(sz);
            }}
          />
        </Flex>
      </Space>

      {/* Modal Thêm */}
      <UserCreate
        open={openCreate}
        onClose={() => setOpenCreate(false)}
        onSuccess={() => {
          fetchUsers();
          setOpenCreate(false);
        }}
      />

      {/* Modal Cập nhật */}
      {editData && (
        <UserEdit
          open={openEdit}
          initialData={editData}
          onClose={() => setOpenEdit(false)}
          onSuccess={() => {
            fetchUsers();
            setOpenEdit(false);
          }}
        />
      )}
    </div>
  );
};

export default UserManagement;
