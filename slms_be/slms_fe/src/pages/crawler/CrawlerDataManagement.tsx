import { useState, useCallback, useEffect, useRef } from 'react';
import { message, Spin, Empty, Card, Typography } from 'antd';
import dayjs from 'dayjs';
import { useNotificationCrawling } from '../../hooks/useNotification';
import { mapStatusToProgress, mapStatusFromAPI } from '../../helper/Topic';
import { StatusCrawling } from '../../types/crawler/enum/crawler.enum';
import {
  // ITopicCrawlingNotification,
  CrawlerSettings,
  CrawlerJob,
  IReceiveNotification,
} from '../../types/crawler/interface/crawler.interface';
import CrawlerControlPanel from './CrawlerControlPanel';
import CrawlerStatsCards from './CrawlerStatsCard';
import CrawlerJobsTable from './CrawlerJobTable';
import CrawlerSettingsModal from './CrawlerSettingModal';
import LimitWarning from '../limit/LimitWarning';
import { GetListPostByTopic } from './GetListPostByTopic';
import './CrawlerStatsCard.css';
import { api } from '../../helper/Post';
import { Topic } from '../../types/topic/interface/topic.interface';
import axiosInstance from '../../configs/AxiosConfig';
import { RobotOutlined } from '@ant-design/icons';

export const CrawlerManagementPage = () => {
  const [crawlerJobs, setCrawlerJobs] = useState<CrawlerJob[]>([]);

  const [loading, setLoading] = useState(false);

  const [settingsModalVisible, setSettingsModalVisible] = useState(false);

  const [pagination, setPagination] = useState({ current: 1, pageSize: 10 });

  const [userProfile, setUserProfile] = useState<{
    maxCrawlTime: number;
    fullName: string;
  } | null>(null);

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
  // const [loadingJobIds, setLoadingJobIds] = useState<Record<string, string>>(
  //   {}
  // );

  const [loadingJobIds, setLoadingJobIds] = useState<Record<string, boolean>>(
    {}
  );

  const signalRJobStatusCache = useRef<Record<string, StatusCrawling>>({});

  const [topics, setTopics] = useState<Topic[]>([]);

  const [postListVisible, setPostListVisible] = useState(false);
  const [selectedTopicId, setSelectedTopicId] = useState<string>('');

  const handleCrawlerNotification = useCallback(
    (notification: string | IReceiveNotification) => {
      try {
        let parsedNotification: IReceiveNotification;

        if (typeof notification === 'string') {
          parsedNotification = JSON.parse(notification);
        } else {
          parsedNotification = notification;
        }

        // Kiểm tra nếu là CrawlingStatus notification
        if (
          parsedNotification.messageCode !== 'CrawlingStatus' ||
          !parsedNotification.data
        ) {
          return;
        }

        const crawlerData = parsedNotification.data;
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

        // Hiển thị thông báo dựa trên status
        if (statusEnum === StatusCrawling.Running) {
          message.success(`Bắt đầu thu thập ${crawlerData.name}`);
        } else if (statusEnum === StatusCrawling.Completed) {
          message.success(`Thu thập ${crawlerData.name} đã hoàn thành`);
        }

        // Có thể sử dụng message từ server thay vì hardcode
        // message.info(parsedNotification.message);
      } catch (error) {
        console.error('Có lỗi đã xảy ra khi thu thập');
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
      message.error('Có lỗi đã xảy ra khi lấy chuyên đề');
    } finally {
      setLoading(false);
    }
  };

  const fetchUserProfile = async () => {
    try {
      const response = await axiosInstance.get('/auth/profile');

      setUserProfile(response.data.data);
    } catch (error) {
      message.error('Có lỗi đã xảy ra khi lấy người dùng');
    }
  };

  useEffect(() => {
    fetchTopics();
    fetchUserProfile();
  }, []);

  return (
    <div>
      <Card>
        <Typography.Title level={3}>
          <RobotOutlined /> Quản lý thu thập dữ liệu
        </Typography.Title>
        {/* 
      <div style={{ padding: '0 24px' }}>
        <LimitWarning />
      </div> */}

        {userProfile?.maxCrawlTime === 0 && (
          <div style={{ padding: '0 24px' }}>
            <LimitWarning />
          </div>
        )}

        <CrawlerControlPanel
          loading={loading}
          onRefresh={fetchTopics}
          onOpenSettings={() => setSettingsModalVisible(true)}
        />

        <CrawlerStatsCards jobs={crawlerJobs} />

        {loading ? (
          <div style={{ display: 'flex', justifyContent: 'center' }}>
            <Spin size="large" />
          </div>
        ) : crawlerJobs.length === 0 ? (
          <Empty description="Chưa có chuyên đề nào" />
        ) : (
          <CrawlerJobsTable
            jobs={crawlerJobs}
            pagination={pagination}
            setPagination={setPagination}
            loadingJobIds={loadingJobIds}
            setLoadingJobIds={setLoadingJobIds}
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
      </Card>
    </div>
  );
};
