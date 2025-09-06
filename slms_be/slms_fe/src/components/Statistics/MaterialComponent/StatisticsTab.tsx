import { Tabs } from 'antd';
import { useState } from 'react';

export default function StatisticTabs() {
  const [activeKey, setActiveKey] = useState<string>('overview');

  const handleTabChange = (key: string) => {
    setActiveKey(key);
  };

  const items = [
    {
      key: 'overview',
      label: 'Tổng quan',
      // children: <ProjectsDashboardPage />,
    },
    // {
  ];

  return (
    <div></div>
  );
}
