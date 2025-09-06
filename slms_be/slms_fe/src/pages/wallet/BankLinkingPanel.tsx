import React from 'react';
import { Space } from 'antd';

import { SecurityAlert } from './SecurityAlert';
import {
  LinkedCard,
  PaymentMethod,
} from '../../types/wallet/interface/wallet.interface';
import { LinkedCardsSection } from './LinkCardSection';
import { PaymentMethodsSection } from './PaymentMethodSection';

interface Props {
  linkedCards: LinkedCard[];
  onSetDefault: (cardId: number) => void;
  onRemoveCard: (cardId: number) => void;
  onMethodSelect: (method: PaymentMethod) => void;
}

export const BankLinkingPanel: React.FC<Props> = ({
  linkedCards,
  onSetDefault,
  onRemoveCard,
  onMethodSelect,
}) => {
  const paymentMethods: PaymentMethod[] = [
    {
      id: 'bank-card',
      name: 'Thẻ ngân hàng',
      icon: (
        <span role="img" aria-label="card">
          💳
        </span>
      ),
      description: 'Liên kết thẻ ATM/Credit Card',
    },
    {
      id: 'e-wallet',
      name: 'Ví điện tử',
      icon: (
        <span role="img" aria-label="wallet">
          👛
        </span>
      ),
      description: 'MoMo, ZaloPay, VNPay',
    },
    {
      id: 'bank-transfer',
      name: 'Chuyển khoản',
      icon: (
        <span role="img" aria-label="bank">
          🏦
        </span>
      ),
      description: 'Chuyển khoản ngân hàng',
    },
  ];

  return (
    <Space direction="vertical" size="large" style={{ width: '100%' }}>
      <LinkedCardsSection
        cards={linkedCards}
        onSetDefault={onSetDefault}
        onRemove={onRemoveCard}
      />
      <PaymentMethodsSection
        methods={paymentMethods}
        onMethodSelect={onMethodSelect}
      />
      <SecurityAlert />
    </Space>
  );
};
