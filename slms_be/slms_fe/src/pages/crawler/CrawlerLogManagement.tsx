// // import { useEffect, useState } from 'react';
// // import { Tabs, Typography, Button } from 'antd';
// // import signalRService from '../../services/signalrService';
// // import { CrawlerManagementPage } from './CrawlerDataManagement';

// // const { Title } = Typography;

// // interface LogMessage {
// //   level: string;
// //   source: string;
// //   category: string;
// //   message: string;
// //   time: string;
// //   eventId?: number;
// //   eventName?: string;
// // }

// // const CrawlerLogPage = () => {
// //   const [apiLogs, setApiLogs] = useState<LogMessage[]>([]);

// //   const [crawlerLogs, setCrawlerLogs] = useState<LogMessage[]>([]);

// //   const [connectionStatus, setConnectionStatus] =
// //     useState<string>('Disconnected');

// //   useEffect(() => {
// //     // Kiểm tra trạng thái kết nối
// //     const checkConnection = () => {
// //       // Giả sử bạn có thể kiểm tra trạng thái kết nối
// //       setConnectionStatus('Connected'); // Cập nhật theo trạng thái thực tế
// //     };

// //     const handleLogMessage = (data: LogMessage) => {
// //       const logEntry = {
// //         ...data,
// //         time: data.time || new Date().toLocaleString(),
// //       };

// //       if (data.source === 'SLMS.API') {
// //         setApiLogs((prev) => [...prev.slice(-200), logEntry]); // Giữ tối đa 100 log
// //       } else if (data.source === 'SLMS.Crawler') {
// //         setCrawlerLogs((prev) => [...prev.slice(-200), logEntry]); // Giữ tối đa 100 log
// //       }
// //     };

// //     checkConnection();

// //     // Đăng ký lắng nghe sự kiện CrawlingLogNotification
// //     const unsubscribe = signalRService.subscribe(
// //       'CrawlingLogNotification',
// //       handleLogMessage
// //     );

// //     return () => {
// //       unsubscribe();
// //     };
// //   }, []);

// //   const clearApiLogs = () => setApiLogs([]);
// //   const clearCrawlerLogs = () => setCrawlerLogs([]);

// //   const formatLogs = (logs: LogMessage[]) => {
// //     return logs
// //       .map(
// //         (log) => `[${log.time}] [${log.level}] [${log.category}] ${log.message}`
// //       )
// //       .join('\n');
// //   };

// //   const tabs = [
// //     {
// //       key: '1',
// //       label: 'Quản lý crawl',
// //       children: <CrawlerManagementPage />,
// //     },
// //     {
// //       key: '2',
// //       label: `Log SLMS.API (${apiLogs.length})`,
// //       children: (
// //         <div>
// //           <div style={{ marginBottom: 16 }}>
// //             <Button onClick={clearApiLogs} type="primary" danger>
// //               Xóa log
// //             </Button>
// //             <span style={{ marginLeft: 16 }}>
// //               Trạng thái: <strong>{connectionStatus}</strong>
// //             </span>
// //           </div>
// //           <pre
// //             style={{
// //               maxHeight: '500px',
// //               overflowY: 'auto',
// //               background: '#000',
// //               color: '#0f0',
// //               padding: '12px',
// //               borderRadius: '8px',
// //               fontSize: '12px',
// //               whiteSpace: 'pre-wrap',
// //             }}
// //           >
// //             {formatLogs(apiLogs) || 'Chưa có log.'}
// //           </pre>
// //         </div>
// //       ),
// //     },
// //     {
// //       key: '3',
// //       label: `Log SLMS.Crawler (${crawlerLogs.length})`,
// //       children: (
// //         <div>
// //           <div style={{ marginBottom: 16 }}>
// //             <Button onClick={clearCrawlerLogs} type="primary" danger>
// //               Xóa log
// //             </Button>
// //           </div>
// //           <pre
// //             style={{
// //               maxHeight: '500px',
// //               overflowY: 'auto',
// //               background: '#000',
// //               color: '#0ff',
// //               padding: '12px',
// //               borderRadius: '8px',
// //               fontSize: '12px',
// //               whiteSpace: 'pre-wrap',
// //             }}
// //           >
// //             {formatLogs(crawlerLogs) || 'Chưa có log.'}
// //           </pre>
// //         </div>
// //       ),
// //     },
// //   ];

// //   return (
// //     <div style={{ padding: 24 }}>
// //       <Title level={3}>Quản lý trình thu thập dữ liệu</Title>
// //       <Tabs defaultActiveKey="1" items={tabs} />
// //     </div>
// //   );
// // };

// // export default CrawlerLogPage;

// import { useState, useCallback, useEffect, useRef } from 'react';
// import { message, Spin, Empty } from 'antd';
// import dayjs from 'dayjs';
// import { useNotificationCrawling } from '../../hooks/useNotification';
// import { mapStatusToProgress, mapStatusFromAPI } from '../../helper/Topic';
// import { StatusCrawling } from '../../types/crawler/enum/crawler.enum';
// import {
//   ITopicCrawlingNotification,
//   CrawlerSettings,
//   CrawlerJob,
// } from '../../types/crawler/interface/crawler.interface';
// import CrawlerControlPanel from './CrawlerControlPanel';
// import CrawlerStatsCards from './CrawlerStatsCard';
// import CrawlerJobsTable from './CrawlerJobTable';
// import CrawlerSettingsModal from './CrawlerSettingModal';
// import LimitWarning from '../limit/LimitWarning';
// import { GetListPostByTopic } from './GetListPostByTopic';
// import './CrawlerStatsCard.css';
// import { api } from '../../helper/Post';
// import { Topic } from '../../types/topic/interface/topic.interface';
// import CrawlerLogTabs from './CrawlerLogTabs';

// export const CrawlerManagementPage = () => {
//   const [crawlerJobs, setCrawlerJobs] = useState<CrawlerJob[]>([]);

//   const [loading, setLoading] = useState(false);

//   const [settingsModalVisible, setSettingsModalVisible] = useState(false);
//   const [pagination, setPagination] = useState({ current: 1, pageSize: 10 });
//   const [settings, setSettings] = useState<CrawlerSettings>({
//     batchSize: 100,
//     delay: 1000,
//     maxRetries: 3,
//     timeout: 30000,
//     dateRange: [
//       dayjs().subtract(7, 'days').startOf('day').toISOString(),
//       dayjs().endOf('day').toISOString(),
//     ],
//     autoSchedule: false,
//     scheduleTime: '09:00',
//     platforms: [1],
//   });
//   const [loadingJobIds, setLoadingJobIds] = useState<Record<string, string>>(
//     {}
//   );

//   const signalRJobStatusCache = useRef<Record<string, StatusCrawling>>({});

//   const [topics, setTopics] = useState<Topic[]>([]);

//   const [postListVisible, setPostListVisible] = useState(false);
//   const [selectedTopicId, setSelectedTopicId] = useState<string>('');

//   const handleCrawlerNotification = useCallback(
//     (notification: string | ITopicCrawlingNotification) => {
//       try {
//         const crawlerData: ITopicCrawlingNotification =
//           typeof notification === 'string'
//             ? JSON.parse(notification)
//             : notification;

//         const statusEnum = mapStatusFromAPI(crawlerData.status);

//         signalRJobStatusCache.current[crawlerData.id] = statusEnum;

//         setCrawlerJobs((prevJobs) =>
//           prevJobs.map((job) =>
//             job.id === crawlerData.id
//               ? {
//                   ...job,
//                   status: statusEnum,
//                   progress: mapStatusToProgress(statusEnum),
//                   lastCrawlDate: crawlerData.lastCrawlDate ?? job.lastCrawlDate,
//                 }
//               : job
//           )
//         );

//         setLoadingJobIds((prev) => {
//           const updated = { ...prev };
//           delete updated[crawlerData.id];
//           return updated;
//         });

//         if (statusEnum === StatusCrawling.Running)
//           message.success(`Đã bắt đầu thu thập ${crawlerData.name}`);
//         if (statusEnum === StatusCrawling.Completed)
//           message.success(`Thu thập ${crawlerData.name} đã hoàn thành`);
//       } catch (error) {
//         console.error('Error parsing crawler notification:', error);
//       }
//     },
//     []
//   );

//   useNotificationCrawling(handleCrawlerNotification);

//   const fetchTopics = async () => {
//     setLoading(true);
//     try {
//       const response = await api.getTopics(1, 50);
//       setTopics(response.items || []);
//       const jobs = response.items.map((topic: Topic) => {
//         const cachedStatus = signalRJobStatusCache.current[topic.id];

//         const apiStatus = mapStatusFromAPI(Number(topic.status));

//         const finalStatus = cachedStatus ?? apiStatus;
//         return {
//           ...topic,
//           status: finalStatus,
//           progress: mapStatusToProgress(finalStatus),
//           totalPosts: 0,
//           crawledPosts: 0,
//         };
//       });
//       setCrawlerJobs(jobs);
//     } catch {
//       message.error('Lỗi khi tải danh sách chuyên đề');
//     } finally {
//       setLoading(false);
//     }
//   };

//   useEffect(() => {
//     fetchTopics();
//   }, []);

//   return (
//     <div className="p-6 bg-gray-50 min-h-screen">
//       <h1 className="text-2xl font-bold mb-4">Quản lý thu thập dữ liệu</h1>

//       <div style={{ padding: '0 24px' }}>
//         <LimitWarning />
//       </div>

//       <CrawlerControlPanel
//         loading={loading}
//         onRefresh={fetchTopics}
//         onOpenSettings={() => setSettingsModalVisible(true)}
//       />

//       <CrawlerStatsCards jobs={crawlerJobs} />

//       <CrawlerLogTabs />

//       {loading ? (
//         <Spin size="large" />
//       ) : crawlerJobs.length === 0 ? (
//         <Empty description="Chưa có chuyên đề nào" />
//       ) : (
//         <CrawlerJobsTable
//           jobs={crawlerJobs}
//           pagination={pagination}
//           setPagination={setPagination}
//           loadingJobIds={loadingJobIds}
//           onViewPosts={(topicId) => {
//             setSelectedTopicId(topicId);
//             setPostListVisible(true);
//           }}
//           onDeleteSuccess={fetchTopics}
//         />
//       )}

//       <CrawlerSettingsModal
//         visible={settingsModalVisible}
//         settings={settings}
//         onClose={() => setSettingsModalVisible(false)}
//         onSave={(newSettings) => setSettings(newSettings)}
//       />

//       <GetListPostByTopic
//         TopicIds={selectedTopicId}
//         visible={postListVisible}
//         onCancel={() => {
//           setPostListVisible(false);
//           setSelectedTopicId('');
//         }}
//       />
//     </div>
//   );
// };

import { useState, useCallback, useEffect, useRef } from 'react';
import { Empty, message, Spin } from 'antd';
import dayjs from 'dayjs';
import { useNotificationCrawling } from '../../hooks/useNotification';
import { mapStatusToProgress, mapStatusFromAPI } from '../../helper/Topic';
import { StatusCrawling } from '../../types/crawler/enum/crawler.enum';
import {
  ITopicCrawlingNotification,
  CrawlerSettings,
  CrawlerJob,
  IReceiveNotification,
} from '../../types/crawler/interface/crawler.interface';
import CrawlerControlPanel from './CrawlerControlPanel';
import CrawlerStatsCards from './CrawlerStatsCard';
import CrawlerSettingsModal from './CrawlerSettingModal';
import LimitWarning from '../limit/LimitWarning';
import { GetListPostByTopic } from './GetListPostByTopic';
import './CrawlerStatsCard.css';
import { api } from '../../helper/Post';
import { Topic } from '../../types/topic/interface/topic.interface';
import CrawlerJobsTable from './CrawlerJobTable';

export const CrawlerDataManagementPage = () => {
  const [crawlerJobs, setCrawlerJobs] = useState<CrawlerJob[]>([]);
  const [loading, setLoading] = useState(false);
  const [settingsModalVisible, setSettingsModalVisible] = useState(false);
  const [pagination, setPagination] = useState({ current: 1, pageSize: 10 });
  const [settings, setSettings] = useState<CrawlerSettings>({
    batchSize: 100,
    delay: 1000,
    maxRetries: 3,
    timeout: 30000,
    dateRange: [
      dayjs().subtract(7, 'days').startOf('day').toISOString(),
      dayjs().endOf('day').toISOString(),
    ],
    autoSchedule: false,
    scheduleTime: '09:00',
    platforms: [1],
  });
  const [loadingJobIds, setLoadingJobIds] = useState<Record<string, string>>(
    {}
  );

  const signalRJobStatusCache = useRef<Record<string, StatusCrawling>>({});

  const [topics, setTopics] = useState<Topic[]>([]);

  const [postListVisible, setPostListVisible] = useState(false);

  const [selectedTopicId, setSelectedTopicId] = useState<string>('');

  const handleCrawlerNotification = useCallback(
    (notification: string | IReceiveNotification) => {
      try {
        // If notification is a string, parse it
        const raw =
          typeof notification === 'string'
            ? JSON.parse(notification)
            : notification;

        // If the notification has a 'data' property, use it (IReceiveNotification shape)
        const crawlerData: ITopicCrawlingNotification =
          'data' in raw && raw.data ? raw.data : raw;

        const statusEnum = mapStatusFromAPI(crawlerData.status);

        signalRJobStatusCache.current[crawlerData.id] = statusEnum;

        setCrawlerJobs((prevJobs) =>
          prevJobs.map((job) =>
            job.id === crawlerData.id
              ? {
                  ...job,
                  status: statusEnum,
                  progress: mapStatusToProgress(statusEnum),
                  lastCrawlDate: crawlerData.lastCrawlDate ?? job.lastCrawlDate,
                }
              : job
          )
        );

        setLoadingJobIds((prev) => {
          const updated = { ...prev };

          delete updated[crawlerData.id];

          return updated;
        });

        if (statusEnum === StatusCrawling.Running) {
          message.success(`Đã bắt đầu thu thập ${crawlerData.name}`);
        }

        if (statusEnum === StatusCrawling.Completed) {
          message.success(`Thu thập ${crawlerData.name} đã hoàn thành`);
        }
      } catch (error) {
        console.error('Error parsing crawler notification:', error);
      }
    },
    []
  );

  useNotificationCrawling(handleCrawlerNotification);

  const fetchTopics = async () => {
    setLoading(true);
    try {
      const response = await api.getTopics(1, 50);
      setTopics(response.items || []);
      const jobs = response.items.map((topic: Topic) => {
        const cachedStatus = signalRJobStatusCache.current[topic.id];
        const apiStatus = mapStatusFromAPI(Number(topic.status));
        const finalStatus = cachedStatus ?? apiStatus;
        return {
          ...topic,
          status: finalStatus,
          progress: mapStatusToProgress(finalStatus),
          totalPosts: 0,
          crawledPosts: 0,
        };
      });
      setCrawlerJobs(jobs);
    } catch {
      message.error('Lỗi khi tải danh sách chuyên đề');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchTopics();
  }, []);

  return (
    <div className="p-6 bg-gray-50 min-h-screen">
      <h1 className="text-2xl font-bold mb-4">Quản lý thu thập dữ liệu</h1>

      <div style={{ padding: '0 24px' }}>
        <LimitWarning />
      </div>

      <CrawlerControlPanel
        loading={loading}
        onRefresh={fetchTopics}
        onOpenSettings={() => setSettingsModalVisible(true)}
      />

      <CrawlerStatsCards jobs={crawlerJobs} />

      {/* Tabs chính chứa Jobs Table và Logs */}
      {/* <CrawlerLogTabs
        jobs={crawlerJobs}
        loading={loading}
        pagination={pagination}
        setPagination={setPagination}
        loadingJobIds={loadingJobIds}
        onViewPosts={(topicId) => {
          setSelectedTopicId(topicId);
          setPostListVisible(true);
        }}
        onDeleteSuccess={fetchTopics}
      /> */}

      {loading ? (
        <Spin size="large" />
      ) : crawlerJobs.length === 0 ? (
        <Empty description="Chưa có chuyên đề nào" />
      ) : (
        <CrawlerJobsTable
          jobs={crawlerJobs}
          pagination={pagination}
          setPagination={setPagination}
          loadingJobIds={loadingJobIds}
          onViewPosts={(topicId) => {
            setSelectedTopicId(topicId);
            setPostListVisible(true);
          }}
          onDeleteSuccess={fetchTopics}
        />
      )}

      <CrawlerSettingsModal
        visible={settingsModalVisible}
        settings={settings}
        onClose={() => setSettingsModalVisible(false)}
        onSave={(newSettings) => setSettings(newSettings)}
      />

      <GetListPostByTopic
        TopicIds={selectedTopicId}
        visible={postListVisible}
        onCancel={() => {
          setPostListVisible(false);
          setSelectedTopicId('');
        }}
      />
    </div>
  );
};
