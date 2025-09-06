import React, { useEffect, useState } from 'react';
import { Typography, Flex, Button, Modal, message, Card, Table } from 'antd';
import axiosInstance from '../../configs/AxiosConfig';
import { IConsultationItem } from '../../types/consultation/interface/consultation.interface';
import { DeleteOutlined } from '@ant-design/icons';
import dayjs from 'dayjs';
import { ExpandableText } from './ExpandableText';
// import { ConsultationEdit } from '../../components/Admin/ConsultationManagement/ConsultationEdit';

const { Title } = Typography;

const ConsultationManagement: React.FC = () => {
  const [data, setData] = useState<IConsultationItem[]>([]);

  const [loading, setLoading] = useState(false);

  const [deletingRowId, setDeletingRowId] = useState<string | null>(null);

  const fetchConsultations = async () => {
    try {
      setLoading(true);

      const response = await axiosInstance.get('/Consultation/consultation');

      setData(response.data.items || []);
    } catch (error) {
      message.error('Đã xảy ra lỗi khi lấy dữ liệu tư vấn');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchConsultations();
  }, []);

  const handleDelete = (record: IConsultationItem) => {
    Modal.confirm({
      title: 'Xác nhận xóa bản ghi tư vấn này?',
      content: `Dữ liệu tư vấn của "${record.fullName}" sẽ bị xóa.`,
      okText: 'Xóa',
      okType: 'danger',
      cancelText: 'Hủy',
      onOk: async () => {
        setDeletingRowId(record.id);
        try {
          const response = await axiosInstance.delete(
            `/Consultation/consultation/${record.id}`
          );

          if (response.data?.statusCode === '200') {
            message.success('Xóa dữ liệu tư vấn thành công');
            fetchConsultations();
          }
        } catch {
          message.error('Có lỗi đã xảy ra khi xóa thất bại');
        } finally {
          setDeletingRowId(null);
        }
      },
    });
  };

  const columns = [
    {
      title: 'STT',
      key: 'index',
      render: (_: any, __: any, index: number) => index + 1,
    },
    {
      title: 'Họ tên',
      dataIndex: 'fullName',
      key: 'fullName',
    },
    {
      title: 'Email',
      dataIndex: 'email',
      key: 'email',
    },
    {
      title: 'Số điện thoại',
      dataIndex: 'phoneNumber',
      key: 'phoneNumber',
    },
    {
      title: 'Nội dung tư vấn',
      dataIndex: 'detailDemand',
      key: 'detailDemand',
      render: (text: string) => <ExpandableText text={text} />,
    },
    {
      title: 'Ngày tạo',
      dataIndex: 'createdDate',
      key: 'createdDate',
      render: (value: string) => dayjs(value).format('YYYY-MM-DD'),
    },
    {
      title: 'Thao tác',
      key: 'action',
      render: (_: any, record: IConsultationItem) => (
        <Flex gap={8}>
          <Button
            type="link"
            danger
            loading={deletingRowId === record.id}
            onClick={() => handleDelete(record)}
          >
            <DeleteOutlined />
            Xóa
          </Button>
        </Flex>
      ),
    },
  ];

  return (
    <Card>
      <Flex vertical gap={16}>
        <Title level={3}>Quản lý tư vấn</Title>

        <Table
          columns={columns}
          dataSource={data}
          rowKey="id"
          loading={loading}
          pagination={false}
          scroll={{ x: 'max-content' }}
        />

        {/* {isModalVisible && editingItem && (
          <ConsultationEdit
            open={true}
            onClose={handleModalClose}
            onSuccess={fetchConsultations}
            initialData={editingItem}
          />
        )} */}
      </Flex>
    </Card>
  );
};

export default ConsultationManagement;
