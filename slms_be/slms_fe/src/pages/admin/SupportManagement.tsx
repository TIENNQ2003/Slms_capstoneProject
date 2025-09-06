import React, { useEffect, useState } from 'react';
import {
  Typography,
  Card,
  Table,
  message,
  Flex,
  Button,
  Select,
  Spin,
  Tag,
  Popconfirm,
} from 'antd';
import axiosInstance from '../../configs/AxiosConfig';
import dayjs from 'dayjs';
import { DeleteOutlined } from '@ant-design/icons';
import { ConsultationStatus } from '../../types/consultation/enum/consultation.enum';
import {
  ISupportedFormItem,
  ISupportItemEdit,
} from '../../types/consultation/interface/consultation.interface';

const { Title } = Typography;
const { Option } = Select;

const statusColorMap: Record<
  ConsultationStatus,
  { color: string; label: string }
> = {
  [ConsultationStatus.Pending]: { color: 'blue', label: 'Đang xử lý' },
  [ConsultationStatus.Cancelled]: { color: 'red', label: 'Đã hủy' },
  [ConsultationStatus.Completed]: { color: 'green', label: 'Hoàn tất' },
  [ConsultationStatus.Closed]: { color: 'gray', label: 'Đã đóng' },
};

const SupportManagement: React.FC = () => {
  const [data, setData] = useState<ISupportedFormItem[]>([]);
  const [loading, setLoading] = useState(false);
  const [updatingId, setUpdatingId] = useState<string | null>(null);
  const [deletingRowId, setDeletingRowId] = useState<string | null>(null);

  // 👉 State cho phân trang
  const [pagination, setPagination] = useState({
    current: 1,
    pageSize: 10,
    total: 0,
  });

  const fetchSupportedForms = async (pageIndex = 1, pageSize = 10) => {
    try {
      setLoading(true);
      const response = await axiosInstance.get(
        `/Consultation/supported-form?pageIndex=${pageIndex}&pageSize=${pageSize}`
      );

      setData(response.data.items || []);
      setPagination({
        current: response.data.pageIndex,
        pageSize: pageSize,
        total: response.data.totalCount,
      });
    } catch (error) {
      message.error('Đã xảy ra lỗi khi lấy dữ liệu hỗ trợ');
    } finally {
      setLoading(false);
    }
  };

  const deleteSupportedForm = async (id: string) => {
    const response = await axiosInstance.delete(
      `/Consultation/supported-form/${id}`
    );

    if (response.data.statusCode === '200') {
      message.success('Xóa dữ liệu hỗ trợ thành công');
      setData((prev) => prev.filter((item) => item.id !== id));
      setPagination((prev) => ({ ...prev, total: prev.total - 1 }));
    } else {
      message.error('Có lỗi đã xảy ra khi xóa dữ liệu hỗ trợ');
    }
  };

  const handleChangeStatus = async (
    id: string,
    newStatus: ConsultationStatus
  ) => {
    try {
      setUpdatingId(id);

      const res = await axiosInstance.put(
        `/Consultation/supported-form/${id}`,
        { status: newStatus }
      );

      if (res.data.statusCode === '200') {
        message.success('Cập nhật dữ liệu hỗ trợ thành công');
        setData((prev) =>
          prev.map((item) =>
            item.id === id ? { ...item, status: newStatus } : item
          )
        );
      } else {
        message.error('Có lỗi đã xảy ra khi cập nhật dữ liêu tư vấn');
      }
    } catch (err) {
      message.error('Có lỗi đã xảy ra khi cập nhật dữ liệu tư vấn');
    } finally {
      setUpdatingId(null);
    }
  };

  useEffect(() => {
    fetchSupportedForms(pagination.current, pagination.pageSize);
  }, []);

  const handleTableChange = (pag: any) => {
    fetchSupportedForms(pag.current, pag.pageSize);
  };

  const columns = [
    {
      title: 'STT',
      key: 'index',
      render: (_: any, __: any, index: number) =>
        (pagination.current - 1) * pagination.pageSize + index + 1,
    },
    {
      title: 'Email',
      dataIndex: 'email',
      key: 'email',
      render: (text: string) => text || '(Không có)',
    },
    {
      title: 'Nội dung hỗ trợ',
      dataIndex: 'detailDemand',
      key: 'detailDemand',
      render: (text: string) => text || '(Không có)',
    },
    {
      title: 'Trạng thái',
      dataIndex: 'status',
      render: (status: ConsultationStatus, record: ISupportedFormItem) => {
        return (
          <Spin spinning={updatingId === record.id} size="small">
            <Select
              value={status}
              onChange={(value) => handleChangeStatus(record.id, value)}
              style={{ minWidth: 100 }}
              dropdownMatchSelectWidth={false}
            >
              {Object.values(ConsultationStatus)
                .filter((value) => typeof value === 'number')
                .map((val) => {
                  const option = statusColorMap[val as ConsultationStatus];
                  return (
                    <Option key={val} value={val}>
                      <Tag
                        color={option.color}
                        style={{ margin: 0, border: 'none' }}
                      >
                        {option.label}
                      </Tag>
                    </Option>
                  );
                })}
            </Select>
          </Spin>
        );
      },
    },
    {
      title: 'Ngày tạo',
      dataIndex: 'createdDate',
      key: 'createdDate',
      render: (value: string) => dayjs(value).format('YYYY-MM-DD HH:mm'),
    },
    {
      title: 'Thao tác',
      key: 'action',
      render: (_: any, record: ISupportItemEdit) => (
        <Flex gap={8}>
          <Popconfirm
            title="Bạn có chắc muốn xoá biểu mẫu này?"
            okText="Xoá"
            cancelText="Huỷ"
            onConfirm={() => deleteSupportedForm(record.id)}
          >
            <Button
              type="link"
              danger
              icon={<DeleteOutlined />}
              loading={deletingRowId === record.id}
            >
              Xoá
            </Button>
          </Popconfirm>
        </Flex>
      ),
    },
  ];

  return (
    <Card>
      <Title level={3}>Danh sách hỗ trợ</Title>
      <Table
        columns={columns}
        dataSource={data}
        rowKey={(record) => record.id}
        loading={loading}
        pagination={pagination}
        onChange={handleTableChange}
        scroll={{ x: 'max-content' }}
      />
    </Card>
  );
};

export default SupportManagement;
