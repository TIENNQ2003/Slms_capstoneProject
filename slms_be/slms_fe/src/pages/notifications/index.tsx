import React, { useEffect, useState } from 'react';
import { Tabs, Skeleton, Badge, Button, Card } from 'antd';
import axiosInstance from '../../configs/AxiosConfig';
import dayjs from 'dayjs';
import { useNavigate } from 'react-router-dom';

// NotificationItem type giống App.tsx
export type NotificationItem = {
  id: string;
  title: string;
  message: string;
  sentDate: string;
  notificationType: number;
  link: string;
  isRead: boolean;
  time: string;
};

const NotificationsPage = () => {
  const [notifications, setNotifications] = useState<NotificationItem[]>([]);
  const [activeTab, setActiveTab] = useState<'all' | 'unread'>('all');
  const [currentPage, setCurrentPage] = useState(1);
  const [hasMorePages, setHasMorePages] = useState(true);
  const [isLoadingNotifications, setIsLoadingNotifications] = useState(false);
  const [notificationCount, setNotificationCount] = useState(0);
  const [justReadIds, setJustReadIds] = useState<string[]>([]);
  const navigate = useNavigate();

  // Tải notifications
  const loadNotifications = async (page: number = 1, filterType?: boolean) => {
    try {
      setIsLoadingNotifications(true);
      const params = new URLSearchParams({
        pageIndex: page.toString(),
        pageSize: '10',
      });
      if (filterType !== undefined) {
        params.append('filterType', filterType.toString());
      }
      const response = await axiosInstance.get(`/Notifications?${params}`);
      if (response.data?.data?.paginationResult?.items) {
        const notificationsData: NotificationItem[] =
          response.data.data.paginationResult.items.map((item: any) => {
            const sent = new Date(item.sentDate);
            const isToday = dayjs(sent).isSame(dayjs(), 'day');
            const isYesterday = dayjs(sent).isSame(
              dayjs().subtract(1, 'day'),
              'day'
            );
            let timeDisplay;
            if (isToday) {
              timeDisplay = `Hôm nay ${sent.toLocaleTimeString()}`;
            } else if (isYesterday) {
              timeDisplay = `Hôm qua ${sent.toLocaleTimeString()}`;
            } else {
              timeDisplay = dayjs(sent).format('DD/MM/YYYY HH:mm:ss');
            }
            return {
              id: item.id,
              title: item.title,
              message: item.message,
              sentDate: item.sentDate,
              notificationType: item.notificationType,
              link: item.link,
              isRead: item.isRead,
              time: timeDisplay,
            };
          });
        if (page === 1) {
          setNotifications(notificationsData);
        } else {
          setNotifications((prev) => [...prev, ...notificationsData]);
        }
        setCurrentPage(page);
        setHasMorePages(response.data.data.paginationResult.totalPages > page);
        if (
          response.data.data.unreadCount !== undefined &&
          page === 1 &&
          filterType === undefined
        ) {
          setNotificationCount(response.data.data.unreadCount);
        }
      }
    } catch (error) {
      // eslint-disable-next-line no-console
      console.error('Có lỗi đã xảy ra khi lấy thông báo');
    } finally {
      setIsLoadingNotifications(false);
    }
  };

  useEffect(() => {
    loadNotifications(1);
    // eslint-disable-next-line
  }, []);

  const handleTabChange = async (key: string) => {
    const newTab = key as 'all' | 'unread';
    setActiveTab(newTab);
    setCurrentPage(1);
    setNotifications([]);
    setIsLoadingNotifications(true);
    const filterType = newTab === 'unread' ? false : undefined;
    await loadNotifications(1, filterType);
    // Mark as read khi chuyển tab chưa đọc
    if (newTab === 'unread' && notifications.length > 0) {
      const unreadIds = notifications.filter((n) => !n.isRead).map((n) => n.id);
      if (unreadIds.length > 0) {
        try {
          await axiosInstance.put('/Notifications/update', {
            notificationIds: unreadIds,
            isRead: true,
          });
          setNotificationCount((c) => Math.max(0, c - unreadIds.length));
        } catch (err) {
          // eslint-disable-next-line no-console
          console.error('Cập nhật thông báo thất bại');
        }
      }
    }
  };

  const handleLoadMore = async () => {
    if (hasMorePages) {
      const filterType = activeTab === 'unread' ? false : undefined;
      await loadNotifications(currentPage + 1, filterType);
      // Nếu đang ở tab tất cả và có notification chưa đọc được load thêm
      if (activeTab === 'all') {
        const newUnreadNotifications = notifications.filter((n) => !n.isRead);
        if (newUnreadNotifications.length > 0) {
          const unreadIds = newUnreadNotifications.map((n) => n.id);
          try {
            await axiosInstance.put('/Notifications/update', {
              notificationIds: unreadIds,
              isRead: true,
            });
            setNotificationCount((c) => Math.max(0, c - unreadIds.length));
          } catch (err) {
            // eslint-disable-next-line no-console
            console.error('Cập nhật thông báo thất bại');
          }
        }
      }
    }
  };

  // Khi mở trang, mark as read tất cả notification chưa đọc (giống popover)
  useEffect(() => {
    if (notifications.length > 0) {
      const unreadIds = notifications.filter((n) => !n.isRead).map((n) => n.id);
      if (unreadIds.length > 0) {
        setNotificationCount((c) => Math.max(0, c - unreadIds.length));
        setJustReadIds(unreadIds);
        axiosInstance
          .put('/Notifications/update', {
            notificationIds: unreadIds,
            isRead: true,
          })
          .catch(() => { });
      }
    }
    // eslint-disable-next-line
  }, [notifications]);

  return (
    <Card>
      <div
        style={{
          display: 'flex',
          alignItems: 'center',
          justifyContent: 'flex-start',
          padding: '16px 24px',
          borderBottom: '1px solid #f0f0f0',
        }}
      >
        <span style={{ fontWeight: 600, fontSize: 20 }}>Thông báo</span>
      </div>
      <Tabs
        activeKey={activeTab}
        onChange={handleTabChange}
        tabBarStyle={{ marginBottom: 0, padding: '0 16px' }}
        items={[
          {
            key: 'all',
            label: 'Tất cả',
            children: (
              <div
                style={{
                  display: 'flex',
                  flexDirection: 'column',
                  height: 'calc(700px - 56px - 48px)',
                }}
              >
                <div
                  className="notification-list"
                  style={{ flex: 1, overflowY: 'auto' }}
                >
                  {isLoadingNotifications ? (
                    <div style={{ padding: '16px' }}>
                      <Skeleton active paragraph={{ rows: 3 }} />
                      <Skeleton active paragraph={{ rows: 2 }} />
                      <Skeleton active paragraph={{ rows: 2 }} />
                    </div>
                  ) : notifications.length === 0 ? (
                    <div className="notification-empty">
                      <span
                        role="img"
                        aria-label="no notification"
                        className="notification-empty-icon"
                      >
                        🔔
                      </span>
                      <div>Chưa có thông báo nào</div>
                    </div>
                  ) : (
                    <>
                      {notifications.map((item, idx) => (
                        <div
                          key={idx}
                          className={`notification-item ${idx === notifications.length - 1
                            ? 'notification-item-last'
                            : ''
                            }`}
                          style={{
                            display: 'flex',
                            alignItems: 'center',
                            padding: 12,
                            borderBottom: '1px solid #f0f0f0',
                            background: !item.isRead ? '#f0f8ff' : '#fff',
                          }}
                        >
                          <div
                            className="notification-item-content"
                            style={{ flex: 1 }}
                          >
                            <div
                              className="notification-item-message"
                              style={{ fontWeight: !item.isRead ? 600 : 400 }}
                            >
                              {item.message}
                            </div>
                            <div className="notification-item-time">
                              {item.time}
                            </div>
                          </div>
                          {!item.isRead && (
                            <div
                              style={{
                                width: 8,
                                height: 8,
                                borderRadius: '50%',
                                background: '#1677ff',
                                marginLeft: 12,
                                flexShrink: 0,
                              }}
                            />
                          )}
                        </div>
                      ))}
                    </>
                  )}
                </div>
                {hasMorePages && (
                  <div className="notification-view-all-header">
                    <span
                      className="notification-view-all-link"
                      onClick={handleLoadMore}
                    >
                      Xem thông báo trước đó
                    </span>
                  </div>
                )}
              </div>
            ),
          },
          {
            key: 'unread',
            label: 'Chưa đọc',
            children: (
              <div
                style={{
                  display: 'flex',
                  flexDirection: 'column',
                  height: 'calc(700px - 56px - 48px)',
                }}
              >
                <div
                  className="notification-list"
                  style={{ flex: 1, overflowY: 'auto' }}
                >
                  {isLoadingNotifications ? (
                    <div style={{ padding: '16px' }}>
                      <Skeleton active paragraph={{ rows: 3 }} />
                      <Skeleton active paragraph={{ rows: 2 }} />
                      <Skeleton active paragraph={{ rows: 2 }} />
                    </div>
                  ) : notifications.length === 0 ? (
                    <div className="notification-empty">
                      <span
                        role="img"
                        aria-label="no notification"
                        className="notification-empty-icon"
                      >
                        🔔
                      </span>
                      <div>Không có thông báo chưa đọc</div>
                    </div>
                  ) : (
                    <>
                      {notifications.map((item, idx) => (
                        <div
                          key={idx}
                          className={`notification-item ${idx === notifications.length - 1
                            ? 'notification-item-last'
                            : ''
                            }`}
                          style={{
                            display: 'flex',
                            alignItems: 'center',
                            padding: 12,
                            borderBottom: '1px solid #f0f0f0',
                            background: !item.isRead ? '#f0f8ff' : '#fff',
                          }}
                        >
                          <div
                            className="notification-item-content"
                            style={{ flex: 1 }}
                          >
                            <div
                              className="notification-item-message"
                              style={{ fontWeight: !item.isRead ? 600 : 400 }}
                            >
                              {item.message}
                            </div>
                            <div className="notification-item-time">
                              {item.time}
                            </div>
                          </div>
                          {!item.isRead && (
                            <div
                              style={{
                                width: 8,
                                height: 8,
                                borderRadius: '50%',
                                background: '#1677ff',
                                marginLeft: 12,
                                flexShrink: 0,
                              }}
                            />
                          )}
                        </div>
                      ))}
                    </>
                  )}
                </div>
                {hasMorePages && (
                  <div className="notification-view-all-header">
                    <span
                      className="notification-view-all-link"
                      onClick={handleLoadMore}
                    >
                      Xem thông báo trước đó
                    </span>
                  </div>
                )}
              </div>
            ),
          },
        ]}
      />
    </Card>
  );
};

export default NotificationsPage;
