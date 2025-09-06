export interface Transaction {
  id: string;
  transactionId: string;
  description: string;
  amount: number;
  type: 'Deposit' | 'Withdraw';
  status: 'Pending' | 'Success' | 'Failed' | 'Cancelled';
  createdDate: string;
  paymentGatewayTransactionId: string;
}
