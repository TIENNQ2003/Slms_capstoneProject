import { Button, Space, Row, Col } from 'antd';
import { SettingOutlined, ReloadOutlined } from '@ant-design/icons';

interface Props {
  loading: boolean;
  onRefresh: () => void;
  onOpenSettings: () => void;
}

const CrawlerControlPanel = ({ loading, onRefresh, onOpenSettings }: Props) => (
  <Row justify="space-between" align="middle" className="mb-4">
    <Col>
      <Space>
        <Button icon={<SettingOutlined />} onClick={onOpenSettings}>
          Cài đặt
        </Button>
        <Button icon={<ReloadOutlined />} onClick={onRefresh} loading={loading}>
          Làm mới
        </Button>
      </Space>
    </Col>
  </Row>
);

export default CrawlerControlPanel;
