import React, { useState } from 'react';
import { Button, Card, Modal, Table, Tag, Typography } from 'antd';

import { TransactionAmount } from './TransactionAmount';
import { Transaction } from '../../types/transaction/interface/transaction.interface';
import axiosInstance from '../../configs/AxiosConfig';
import dayjs from 'dayjs';
import {
  CheckCircleOutlined,
  ClockCircleOutlined,
  CloseCircleOutlined,
  StopOutlined,
} from '@ant-design/icons';

const { Text } = Typography;

interface Props {
  transactions: Transaction[];
  pagination: {
    page: number;
    pageSize: number;
    total: number;
  };
  onTableChange: (pagination: { current: number; pageSize: number }) => void;
}

export const TransactionHistoryTable: React.FC<Props> = ({
  transactions,
  pagination = { page: 1, pageSize: 10, total: 0 },
  onTableChange = () => {},
}) => {
  const [loadingDetail, setLoadingDetail] = useState(false);

  const [detailModal, setDetailModal] = useState<{
    open: boolean;
    data?: Transaction;
  }>({
    open: false,
  });

  const getStatusText = (status: string) => {
    switch (status) {
      case 'Pending':
        return (
          <>
            <ClockCircleOutlined style={{ color: '#faad14', marginRight: 6 }} />
            Đang chờ xử lý
          </>
        );
      case 'Success':
        return (
          <>
            <CheckCircleOutlined style={{ color: '#52c41a', marginRight: 6 }} />
            Thành công
          </>
        );
      case 'Failed':
        return (
          <>
            <CloseCircleOutlined style={{ color: '#ff4d4f', marginRight: 6 }} />
            Đã gặp sự cố
          </>
        );
      case 'Cancelled':
        return (
          <>
            <StopOutlined style={{ color: '#d9d9d9', marginRight: 6 }} />
            Đã bị hủy
          </>
        );
      default:
        return status;
    }
  };

  const handleViewDetail = async (id: string) => {
    setLoadingDetail(true);
    try {
      const res = await axiosInstance.get(`/Transactions/transaction/${id}`);
      setDetailModal({ open: true, data: res.data.data });
    } catch (error) {
      console.error('Failed to fetch detail', error);
    } finally {
      setLoadingDetail(false);
    }
  };

  const columns = [
    {
      title: 'Mã giao dịch',
      dataIndex: 'paymentGatewayTransactionId',
      key: 'paymentGatewayTransactionId',
      width: 240,
      render: (paymentGatewayTransactionId: string) => (
        <Text code>{paymentGatewayTransactionId}</Text>
      ),
    },
    {
      title: 'Mô tả',
      dataIndex: 'description',
      key: 'description',
      width: 180,
      render: (desc: string) => (
        <Typography.Paragraph ellipsis={{ rows: 2 }}>
          {desc}
        </Typography.Paragraph>
      ),
    },
    {
      title: 'Số tiền',
      dataIndex: 'amount',
      key: 'amount',
      width: 200,
      render: (amount: number, record: Transaction) => (
        <TransactionAmount amount={amount} type={record.type} />
      ),
    },
    {
      title: 'Trạng thái',
      dataIndex: 'status',
      key: 'status',
      width: 130,
      render: (status: string) => (
        <Tag
          color={
            status === 'Success'
              ? 'green'
              : status === 'Pending'
                ? 'gold'
                : 'red'
          }
        >
          {getStatusText(status)}
        </Tag>
      ),
    },
    {
      title: 'Thời gian giao dịch',
      dataIndex: 'createdAt',
      key: 'createdAt',
      width: 160,
      render: (date: string) => (
        <Text type="secondary">
          {dayjs(date).format('HH:mm:ss DD/MM/YYYY')}
        </Text>
      ),
    },
    {
      title: 'Thao tác',
      key: 'actions',
      width: 120,
      render: (_: unknown, record: Transaction) => (
        <Button type="link" onClick={() => handleViewDetail(record.id)}>
          Xem chi tiết
        </Button>
      ),
    },
  ];

  return (
    <>
      <Card className="transaction-history" title="Lịch sử giao dịch">
        <Table
          columns={columns}
          dataSource={transactions}
          rowKey="id"
          pagination={{
            current: pagination.page,
            pageSize: pagination.pageSize,
            total: pagination.total,
            showSizeChanger: true,
            onChange: (page, pageSize) =>
              onTableChange({ current: page, pageSize }),
            showTotal: (total, range) =>
              `${range[0]}-${range[1]} trong ${total} giao dịch`,
            pageSizeOptions: ['10', '25', '50'],
          }}
          scroll={{ x: 1000 }}
          size="middle"
          className="transaction-table"
        />
      </Card>

      <Modal
        title="Chi tiết giao dịch"
        open={detailModal.open}
        onCancel={() => setDetailModal({ open: false })}
        footer={null}
        confirmLoading={loadingDetail}
      >
        {detailModal.data ? (
          <>
            <p>
              <strong>Mã giao dịch:</strong>{' '}
              {detailModal.data.paymentGatewayTransactionId}
            </p>
            <p>
              <strong>Loại:</strong> {detailModal.data.type}
            </p>
            <p>
              <strong>Số tiền:</strong>{' '}
              {detailModal.data.amount.toLocaleString('vi-VN')} VNĐ
            </p>
            {/* <p>
              <strong>Phương thức:</strong> {detailModal.data.}
            </p> */}
            <p>
              <strong>Thời gian:</strong> {detailModal.data.description}
            </p>
            <p>
              <strong>Mô tả:</strong> {detailModal.data.description}
            </p>
          </>
        ) : (
          <Text type="secondary">Đang tải dữ liệu...</Text>
        )}
      </Modal>
    </>
  );
};
