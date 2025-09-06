import React, { useEffect, useState } from 'react';
import { TransactionHistoryTable } from './TransactionHistoryTable';
import axiosInstance from '../../configs/AxiosConfig';
import { Spin, message } from 'antd';
import { Transaction } from '../../types/transaction/interface/transaction.interface';

export const TransactionHistoryPage = () => {
  const [transactions, setTransactions] = useState<Transaction[]>([]);

  const [loading, setLoading] = useState(false);

  const [pagination, setPagination] = useState({
    page: 1,
    pageSize: 10,
    total: 0,
  });

  const fetchTransactions = async (page: number, pageSize: number) => {
    setLoading(true);
    try {
      const res = await axiosInstance.get(`/Transactions/transactions`, {
        params: {
          Page: page,
          PageSize: pageSize,
        },
      });
      const data = res.data?.data;

      setTransactions(data.items);

      setPagination({
        page,
        pageSize,
        total: data.totalCount,
      });
    } catch (err) {
      message.error('Lỗi khi tải lịch sử giao dịch');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchTransactions(pagination.page, pagination.pageSize);
  }, []);

  const handleTableChange = (pagination: any) => {
    fetchTransactions(pagination.current, pagination.pageSize);
  };

  return (
    <Spin spinning={loading}>
      <TransactionHistoryTable
        transactions={transactions}
        pagination={pagination}
        onTableChange={handleTableChange}
      />
    </Spin>
  );
};
