import React from 'react';
import { BreadcrumbProps, Space, Typography } from 'antd';

import './styles.css';

type Props = {
  title: string;
  breadcrumbs: BreadcrumbProps['items'];
} & React.HTMLAttributes<HTMLDivElement>;

export const PageHeader = ({ title, ...others }: Props) => {
  return (
    <div {...others}>
      <Space direction="vertical" size="small" style={{ margin: '20px 0px' }}>
        <Typography.Title level={2} style={{ padding: 0, margin: 0 }}>
          {title}
        </Typography.Title>
      </Space>
    </div>
  );
};
