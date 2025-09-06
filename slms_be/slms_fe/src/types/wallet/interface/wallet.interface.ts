export interface LinkedCard {
  id: number;
  bankName: string;
  cardNumber: string;
  isDefault: boolean;
}

export interface PaymentMethod {
  id: string;
  name: string;
  icon: React.ReactNode;
  description: string;
}

export type TransactionStatus = 'completed' | 'pending' | 'failed';

export interface Transaction {
  id: number;
  type: 'deposit' | 'withdraw' | 'payment';
  amount: number;
  description: string;
  status: TransactionStatus;
  createdAt: string;
  transactionId: string;
}

export interface WalletInfo {
  balance: number;
  currency: string;
}
