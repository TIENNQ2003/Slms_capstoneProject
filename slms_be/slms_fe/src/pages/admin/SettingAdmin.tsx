import React from 'react';
import { Tabs, Flex, Typography } from 'antd';
import { SettingOutlined } from '@ant-design/icons';
import SettingNotification from '../../components/Admin/SettingAdmin/SettingNotification';
import SettingBill from '../../components/Admin/SettingAdmin/SettingBill';
import SettingSystem from '../../components/Admin/SettingAdmin/SettingSystem';

const { TabPane } = Tabs;
const { Title } = Typography;

const SettingAdmin: React.FC = () => {
  return (
    <div
      style={{
        padding: '24px 40px',
        background: '#fff',
        minHeight: '100vh',
        borderRadius: '30px',
      }}
    >
      <Flex justify="space-between" align="center">
        <Title level={3}>
          <SettingOutlined /> Cài đặt
        </Title>
      </Flex>

      <Tabs defaultActiveKey="5" style={{ marginTop: 24 }}>
        <TabPane tab="Hệ thống" key="1">
          <SettingSystem />
        </TabPane>

        <TabPane tab="Profile" key="3">
          <p>Coming soon...</p>
        </TabPane>

        <TabPane tab="Password" key="4">
          <p>Coming soon...</p>
        </TabPane>
        <TabPane tab="Team" key="5">
          <p>Coming soon...</p>
        </TabPane>

        <TabPane tab="Gói" key="6">
          <SettingBill />
        </TabPane>

        <TabPane tab="Plan" key="7">
          <p>Coming soon...</p>
        </TabPane>
        <TabPane tab="Email" key="8">
          <p>Coming soon...</p>
        </TabPane>
        <TabPane tab="Thông báo" key="9">
          <SettingNotification />
        </TabPane>
      </Tabs>
    </div>
  );
};

export default SettingAdmin;
