import { useEffect, useState } from 'react';
import { Tabs, Button, Spin, Empty } from 'antd';
import signalRService from '../../services/signalrService';
import CrawlerJobsTable from './CrawlerJobTable';
import { CrawlerJob } from '../../types/crawler/interface/crawler.interface';

interface LogMessage {
  level: string;
  source: string;
  category: string;
  message: string;
  time: string;
  eventId?: number;
  eventName?: string;
}

interface CrawlerLogTabsProps {
  jobs: CrawlerJob[];
  loading: boolean;
  pagination: { current: number; pageSize: number };
  setPagination: (pagination: { current: number; pageSize: number }) => void;
  loadingJobIds: Record<string, string>;
  onViewPosts: (topicId: string) => void;
  onDeleteSuccess: () => void;
}

const CrawlerLogTabs = ({
  jobs,
  loading,
  pagination,
  setPagination,
  loadingJobIds,
  onViewPosts,
  onDeleteSuccess,
}: CrawlerLogTabsProps) => {
  const [apiLogs, setApiLogs] = useState<LogMessage[]>([]);
  const [crawlerLogs, setCrawlerLogs] = useState<LogMessage[]>([]);
  const [connectionStatus, setConnectionStatus] = useState('Disconnected');

  useEffect(() => {
    setConnectionStatus('Connected');

    const handleLogMessage = (data: LogMessage) => {
      const logEntry = {
        ...data,
        time: data.time || new Date().toLocaleString(),
      };

      if (data.source === 'SLMS.API') {
        setApiLogs((prev) => [...prev.slice(-200), logEntry]);
      } else if (data.source === 'SLMS.Crawler') {
        setCrawlerLogs((prev) => [...prev.slice(-200), logEntry]);
      }
    };

    const unsubscribe = signalRService.subscribe(
      'CrawlingLogNotification',
      handleLogMessage
    );

    return () => {
      unsubscribe();
    };
  }, []);

  const formatLogs = (logs: LogMessage[]) =>
    logs
      .map(
        (log) => `[${log.time}] [${log.level}] [${log.category}] ${log.message}`
      )
      .join('\n');

  const clearApiLogs = () => setApiLogs([]);
  const clearCrawlerLogs = () => setCrawlerLogs([]);

  const tabItems = [
    {
      key: '1',
      label: `Quản lý thu thập (${jobs.length})`,
      children: (
        <div>
          {loading ? (
            <div style={{ textAlign: 'center', padding: '50px' }}>
              <Spin size="large" />
            </div>
          ) : jobs.length === 0 ? (
            <Empty description="Chưa có chuyên đề nào" />
          ) : (
            <CrawlerJobsTable
              jobs={jobs}
              pagination={pagination}
              setPagination={setPagination}
              loadingJobIds={loadingJobIds}
              onViewPosts={onViewPosts}
              onDeleteSuccess={onDeleteSuccess}
            />
          )}
        </div>
      ),
    },
    {
      key: '2',
      label: `Lịch sử hệ thống (${apiLogs.length})`,
      children: (
        <div>
          <div style={{ marginBottom: 16 }}>
            <Button onClick={clearApiLogs} type="primary" danger>
              Xóa log
            </Button>
            <span style={{ marginLeft: 16 }}>
              Trạng thái: <strong>{connectionStatus}</strong>
            </span>
          </div>
          <pre
            style={{
              maxHeight: '400px',
              overflowY: 'auto',
              background: '#000',
              color: '#0f0',
              padding: '12px',
              borderRadius: '8px',
              fontSize: '12px',
              whiteSpace: 'pre-wrap',
            }}
          >
            {formatLogs(apiLogs) || 'Chưa có log.'}
          </pre>
        </div>
      ),
    },
    {
      key: '3',
      label: `Lịch sử thu thập theo chuyên đề (${crawlerLogs.length})`,
      children: (
        <div>
          <div style={{ marginBottom: 16 }}>
            <Button onClick={clearCrawlerLogs} type="primary" danger>
              Xóa log
            </Button>
          </div>
          <pre
            style={{
              maxHeight: '400px',
              overflowY: 'auto',
              background: '#000',
              color: '#0ff',
              padding: '12px',
              borderRadius: '8px',
              fontSize: '12px',
              whiteSpace: 'pre-wrap',
            }}
          >
            {formatLogs(crawlerLogs) || 'Chưa có log.'}
          </pre>
        </div>
      ),
    },
  ];

  return (
    <Tabs
      defaultActiveKey="1"
      type="card"
      style={{ margin: '24px 0' }}
      items={tabItems}
    />
  );
};

export default CrawlerLogTabs;
