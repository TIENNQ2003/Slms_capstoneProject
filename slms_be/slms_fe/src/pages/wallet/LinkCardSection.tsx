import React from 'react';
import { Card, Space } from 'antd';
import { LinkedCard } from '../../types/wallet/interface/wallet.interface';
import { LinkedCardItem } from './LinkCardItem';

interface Props {
  cards: LinkedCard[];
  onSetDefault: (id: number) => void;
  onRemove: (id: number) => void;
}

export const LinkedCardsSection: React.FC<Props> = ({
  cards,
  onSetDefault,
  onRemove,
}) => (
  <Card title="Thẻ đã liên kết">
    <Space direction="vertical" style={{ width: '100%' }}>
      {cards.map((card) => (
        <LinkedCardItem
          key={card.id}
          card={card}
          onSetDefault={onSetDefault}
          onRemove={onRemove}
        />
      ))}
    </Space>
  </Card>
);
