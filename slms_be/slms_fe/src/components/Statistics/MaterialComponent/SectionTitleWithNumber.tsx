import React from 'react';
import { Typography } from 'antd';

interface SectionTitleWithNumberProps {
  number: number;
  text: string;
  color?: string;
}

const SectionTitleWithNumber: React.FC<SectionTitleWithNumberProps> = ({
  number,
  text,
  color = '#1890ff',
}) => {
  return (
    <div style={{ display: 'flex', alignItems: 'center', marginBottom: 12 }}>
      <div
        style={{
          backgroundColor: color,
          color: '#fff',
          borderRadius: '50%',
          width: 24,
          height: 24,
          display: 'flex',
          alignItems: 'center',
          justifyContent: 'center',
          fontSize: 12,
          fontWeight: 'bold',
          marginRight: 8,
        }}
      >
        {number}
      </div>
      <Typography.Text strong style={{ fontSize: 15 }}>
        {text}
      </Typography.Text>
    </div>
  );
};

export default SectionTitleWithNumber;
