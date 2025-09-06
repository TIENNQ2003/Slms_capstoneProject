import React from 'react';
import { Card, Col, Row } from 'antd';

import { PaymentMethodCard } from './PaymentMethodCard';
import { PaymentMethod } from '../../types/wallet/interface/wallet.interface';

interface Props {
  methods: PaymentMethod[];
  onMethodSelect: (method: PaymentMethod) => void;
}

export const PaymentMethodsSection: React.FC<Props> = ({
  methods,
  onMethodSelect,
}) => (
  <Card title="Phương thức nạp tiền">
    <Row gutter={[16, 16]}>
      {methods.map((method, index) => (
        <Col xs={24} md={8} key={index}>
          <PaymentMethodCard method={method} onClick={onMethodSelect} />
        </Col>
      ))}
    </Row>
  </Card>
);
