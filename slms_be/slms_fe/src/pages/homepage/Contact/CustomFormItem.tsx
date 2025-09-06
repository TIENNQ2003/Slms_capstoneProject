import { Form } from 'antd';
import React from 'react';

interface Props {
  label?: string;
  children: React.ReactNode;
  [key: string]: any;
}

const CustomFormItem: React.FC<Props> = ({ label, children, ...rest }) => (
  <Form.Item
    label={
      label ? (
        <span style={{ fontWeight: 700, color: '#000' }}>{label}</span>
      ) : undefined
    }
    {...rest}
  >
    {children}
  </Form.Item>
);

export default CustomFormItem;
