import React, { useEffect, useState } from 'react'; import { Button, Col, Row, Table, Tag } from 'antd'; import axiosInstance from '../../../configs/AxiosConfig'; import { TransactionTypeOption } from './TransactionTypeOption'; import dayjs from 'dayjs';
import { ReloadOutlined } from '@ant-design/icons';
const TransactionTable = () => {
    const getTransactionTypeTag = (type: number) => {
        switch (type) {
            case 0: return <Tag color="green">Nạp tiền</Tag>;
            case 1: return <Tag color="red">Rút tiền</Tag>;
            case 2: return <Tag color="blue">Mua hàng</Tag>;
            case 3: return <Tag color="orange">Hoàn trả</Tag>;
            default: return <Tag>Không xác định</Tag>;
        }
    };

    const getTransactionStatusTag = (status: number) => {
        switch (status) {
            case 0: return <Tag color="processing">Chờ xử lý</Tag>;
            case 1: return <Tag color="success">Thành công</Tag>;
            case 2: return <Tag color="error">Thất bại</Tag>;
            case 2: return <Tag color="red-inverse">Bị hủy</Tag>;
            default: return <Tag>Không xác định</Tag>;
        }
    };

    const [transactions, setTransactions] = useState<any[]>([]);
    const [pagination, setPagination] = useState({ pageIndex: 1, pageSize: 10, total: 0 });

    const fetchTransactions = async () => {
        const res = await axiosInstance.get('/admin/adminStatistics/wallet-transaction-statistic', {
            params: {
                pageIndex: pagination.pageIndex,
                pageSize: pagination.pageSize,
            },
        });
        setTransactions(res.data.items);
        setPagination(prev => ({ ...prev, total: res.data.totalCount }));
    };
    useEffect(() => {
        fetchTransactions();
        if (pagination.pageIndex === 1) {
            const interval = setInterval(() => {
                fetchTransactions();
            }, 30000);
            return () => clearInterval(interval);
        }
    }, [pagination.pageIndex]);

    const columns = [
        {
            title: 'Ngày',
            dataIndex: 'createdDate',
            key: 'date',
            width: 150,
            render: (val: string) => (
                <div>
                    <div>{dayjs(val).format('YYYY-MM-DD')}</div>
                    <div style={{ color: '#888', fontSize: 15 }}>{dayjs(val).format('HH:mm:ss')}</div>
                </div>
            ),
        },
        {
            title: 'Tên người dùng',
            dataIndex: 'userName',
            key: 'userName',
            width: 200,
            render: (val: string) => val,
        },
        {
            title: 'Loại',
            dataIndex: 'type',
            key: 'type',
            width: 120,
            render: (val: number) => getTransactionTypeTag(val),
        },
        {
            title: 'Số tiền',
            dataIndex: 'amount',
            key: 'amount',
            width: 140,
            render: (val: number) => (
                <div style={{ color: 'black', fontWeight: 400, fontSize: 15 }}>{val.toLocaleString() + ' VND'}</div>
            ),

        },
        {
            title: 'Trạng thái',
            dataIndex: 'status',
            key: 'status',
            width: 120,
            render: (val: number) => getTransactionStatusTag(val),
        },
        {
            title: 'Mô tả',
            dataIndex: 'description',
            key: 'description',
        },
    ];

    return (
        <>
            <Table
                rowKey={(record) => record.id}
                dataSource={transactions}
                columns={columns}
                pagination={{
                    current: pagination.pageIndex,
                    pageSize: pagination.pageSize,
                    total: pagination.total,
                    onChange: (page) => setPagination(prev => ({ ...prev, pageIndex: page })),
                }}
            />
        </>

    );
};

export default TransactionTable;