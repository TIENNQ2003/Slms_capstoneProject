// File: components/Wallet/WalletDashboard.tsx
import React, { useEffect, useState } from 'react';
import { Card, Tabs, Space, message } from 'antd';
import { CreditCardOutlined, HistoryOutlined } from '@ant-design/icons';
import { WalletHeader } from './WalletHeader';
import { WalletBalanceCard } from './WalletBalanceCard';
import {
  LinkedCard,
  PaymentMethod,
  WalletInfo,
} from '../../types/wallet/interface/wallet.interface';
import { TransactionHistoryTable } from './TransactionHistoryTable';
import { BankLinkingPanel } from './BankLinkingPanel';
import './General.css';
import axiosInstance from '../../configs/AxiosConfig';
import { Transaction } from '../../types/transaction/interface/transaction.interface';
import DepositPackageModal from './PackageDepositModal';

const { TabPane } = Tabs;

export const WalletDashboard: React.FC = () => {
  const [activeTab, setActiveTab] = useState('account');
  const [isModalVisible, setModalVisible] = useState(false);

  const [walletData, setWalletData] = useState<WalletInfo>({
    balance: 0,
    currency: 'VNĐ',
  });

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
      const res = await axiosInstance.get('/Transactions/transactions', {
        params: { Page: page, PageSize: pageSize },
      });
      const data = res.data?.data;
      if (data?.items) {
        setTransactions(data.items);
        setPagination({ page, pageSize, total: data.totalCount });
      }
    } catch (error) {
      console.error('Lỗi lấy lịch sử giao dịch:', error);
    } finally {
      setLoading(false);
    }
  };

  const fetchWalletBalance = async () => {
    try {
      const res = await axiosInstance.get('/Transactions/wallet');
      if (res.data?.statusCode === '200') {
        setWalletData({
          balance: res.data.data.balance,
          currency: 'VND',
        });
      }
    } catch (error) {
      console.error('Lỗi lấy số dư ví:', error);
    }
  };

  useEffect(() => {
    fetchWalletBalance();
    fetchTransactions(pagination.page, pagination.pageSize);
  }, []);

  const [linkedCards, setLinkedCards] = useState<LinkedCard[]>([
    {
      id: 1,
      bankName: 'Vietcombank',
      cardNumber: '**** **** **** 1234',
      isDefault: true,
    },
    {
      id: 2,
      bankName: 'Techcombank',
      cardNumber: '**** **** **** 5678',
      isDefault: false,
    },
  ]);

  const handleDeposit = () => {
    setModalVisible(true);
  };

  const handleTableChange = (pagination: any) => {
    fetchTransactions(pagination.current, pagination.pageSize);
  };

  const handleSetDefaultCard = (cardId: number) => {
    setLinkedCards((prev) =>
      prev.map((card) => ({
        ...card,
        isDefault: card.id === cardId,
      }))
    );
  };

  const handleAmountSelect = async (amount: number, plus: number) => {
    setModalVisible(false);
    try {
      const payload = {
        amount,
        plus,
        description: 'Nạp tiền vào ví',
        items: [{ name: 'Nạp tiền', quantity: 1, price: amount }],
        cancelUrl: `${import.meta.env.VITE_FE_BASE_URL}/wallet`,
        returnUrl: `${
          import.meta.env.VITE_FE_BASE_URL
        }/wallet/checkout/success`,
      };

      const res = await axiosInstance.post('/PayOs/payment-deposit', payload);

      if (res.data.statusCode === '200') {
        window.location.href = res.data.data.checkoutUrl;
      }
    } catch (err) {
      message.error('Gặp lỗi khi khởi tạo giao dịch!.Hãy thử lại');
      throw err;
    }
  };

  const handleRemoveCard = (cardId: number) => {
    setLinkedCards((prev) => prev.filter((card) => card.id !== cardId));
  };

  const handleMethodSelect = (method: PaymentMethod) => {
    console.log('Selected payment method:', method);
  };

  return (
    <div className="wallet-dashboard">
      <style>{`/* include styles here or use external css */`}</style>
      <Space direction="vertical" size="large" style={{ width: '100%' }}>
        <WalletHeader />

        <WalletBalanceCard
          balance={walletData.balance}
          currency={walletData.currency}
          onDeposit={handleDeposit}
        />

        <Card className="main-tabs">
          <Tabs activeKey={activeTab} onChange={setActiveTab} size="large">
            <TabPane
              tab={
                <span>
                  <CreditCardOutlined style={{ marginRight: 5 }} />
                  Tài khoản & Nạp tiền
                </span>
              }
              key="account"
            >
              <BankLinkingPanel
                linkedCards={linkedCards}
                onSetDefault={handleSetDefaultCard}
                onRemoveCard={handleRemoveCard}
                onMethodSelect={handleMethodSelect}
              />
            </TabPane>

            <TabPane
              tab={
                <span>
                  <HistoryOutlined style={{ marginRight: 5 }} />
                  Lịch sử giao dịch
                </span>
              }
              key="history"
            >
              <TransactionHistoryTable
                transactions={transactions}
                pagination={pagination}
                onTableChange={handleTableChange}
              />
            </TabPane>
          </Tabs>
        </Card>
        <DepositPackageModal
          visible={isModalVisible}
          onClose={() => setModalVisible(false)}
          onConfirm={handleAmountSelect}
        />
      </Space>
    </div>
  );
};

export default WalletDashboard;
