import {
  Button,
  Dropdown,
  Flex,
  FloatButton,
  Layout,
  MenuProps,
  message,
  theme,
  Tooltip,
  Badge,
  Popover,
  notification,
  Tabs,
  Skeleton,
} from 'antd';
import { useLocation, useNavigate } from 'react-router-dom';
import { ReactNode, useEffect, useRef, useState, createContext } from 'react';
import {
  LogoutOutlined,
  MenuFoldOutlined,
  MenuUnfoldOutlined,
  UserOutlined,
  BellOutlined,
} from '@ant-design/icons';
import {
  CSSTransition,
  SwitchTransition,
  TransitionGroup,
} from 'react-transition-group';
import { useMediaQuery } from 'react-responsive';
import SideNav from './SideNav.tsx';
import HeaderNav from './HeaderNav.tsx';

import { useNotification } from '../../hooks/useNotification';
import { getCurrentUserId } from '../../services/authService';
import axiosInstance from '../../configs/AxiosConfig.ts';
import './App.css';
import anonymousAvatar from '../../assets/anonymous_avatar.jpg';
import dayjs from 'dayjs';
import { NProgress } from '../../components/Nprogress/Progress.tsx';
import { useQueryClient } from '@tanstack/react-query';

const { Content } = Layout;

type AppLayoutProps = {
  children: ReactNode;
};

type NotificationItem = {
  id: string;
  title: string;
  message: string;
  sentDate: string;
  notificationType: number;
  link: string;
  isRead: boolean;
  time: string;
};

export const NotificationContext = createContext<{
  count: number;
  increment: (message?: string) => void;
  notifications: NotificationItem[];
}>({
  count: 0,
  increment: () => {},
  notifications: [],
});

const NotificationBell = ({
  notificationCount,
  setNotificationCount,
  notifications,
  setNotifications,
  activeTab,
  onTabChange,
  onLoadMore,
  onViewAll,
  hasMorePages,
  currentPage,
  isLoadingNotifications,
}: {
  notificationCount: number;
  setNotificationCount: (count: number) => void;
  notifications: NotificationItem[];
  setNotifications: (notifications: NotificationItem[]) => void;
  activeTab: 'all' | 'unread';
  onTabChange: (key: string) => void;
  onLoadMore: () => void;
  onViewAll: () => void;
  hasMorePages: boolean;
  currentPage: number;
  isLoadingNotifications: boolean;
}) => {
  const [open, setOpen] = useState(false);
  const [justReadIds, setJustReadIds] = useState<string[]>([]);

  const content = (
    <div className="notification-popover">
      <div
        className="notification-header"
        style={{
          display: 'flex',
          alignItems: 'center',
          justifyContent: 'space-between',
        }}
      >
        <span>
          <BellOutlined className="notification-header-icon" />
          Thông báo
        </span>
        <span
          className="notification-view-all-link"
          style={{
            color: '#1890ff',
            cursor: 'pointer',
            fontWeight: 500,
            fontSize: 14,
          }}
          onClick={onViewAll}
        >
          Xem tất cả
        </span>
      </div>

      <Tabs
        activeKey={activeTab}
        onChange={onTabChange}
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
                  height: '300px',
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
                          className={`notification-item ${
                            idx === notifications.length - 1
                              ? 'notification-item-last'
                              : ''
                          }`}
                          style={{
                            display: 'flex',
                            alignItems: 'center',
                            background: !item.isRead ? '#f0f8ff' : '#fff',
                            padding: 12,
                            borderBottom: '1px solid #f0f0f0',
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
                {hasMorePages && currentPage < 2 && (
                  <div className="notification-view-all-header">
                    <span
                      className="notification-view-all-link"
                      onClick={onLoadMore}
                    >
                      Xem thông báo trước đó
                    </span>
                  </div>
                )}
                {currentPage >= 2 && false && (
                  <div className="notification-view-all-header">
                    <span
                      className="notification-view-all-link"
                      onClick={onViewAll}
                    >
                      Xem tất cả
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
                  height: '300px',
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
                          className={`notification-item ${
                            idx === notifications.length - 1
                              ? 'notification-item-last'
                              : ''
                          }`}
                          style={{
                            display: 'flex',
                            alignItems: 'center',
                            background: !item.isRead ? '#f0f8ff' : '#fff',
                            padding: 12,
                            borderBottom: '1px solid #f0f0f0',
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
                {hasMorePages && currentPage < 2 && (
                  <div className="notification-view-all-header">
                    <span
                      className="notification-view-all-link"
                      onClick={onLoadMore}
                    >
                      Xem thông báo trước đó
                    </span>
                  </div>
                )}
                {currentPage >= 2 && (
                  <div className="notification-view-all-header">
                    <span
                      className="notification-view-all-link"
                      onClick={onViewAll}
                    >
                      Xem tất cả
                    </span>
                  </div>
                )}
              </div>
            ),
          },
        ]}
      />
    </div>
  );

  const handlePopoverOpenChange = async (open: boolean) => {
    setOpen(open);
    if (open) {
      // Khi mở popover, cập nhật badge và gọi API update nhưng không cập nhật local state
      const unreadNotifications = notifications.filter((n) => !n.isRead);
      if (unreadNotifications.length > 0) {
        const unreadIds = unreadNotifications.map((n) => n.id);

        // Cập nhật badge ngay lập tức
        const newUnreadCount = Math.max(
          0,
          notificationCount - unreadIds.length
        );
        setNotificationCount(newUnreadCount);

        setJustReadIds(unreadIds);

        try {
          await axiosInstance.put('/Notifications/update', {
            notificationIds: unreadIds,
            isRead: true,
          });
          console.log('Marked notifications as read:', unreadIds);
        } catch (err) {
          console.error('Cập nhật trạng thái đọc thất bại', err);
        }
      } else {
        setJustReadIds([]);
      }
    } else {
      setJustReadIds([]);
    }
  };

  return (
    <Popover
      content={content}
      trigger="click"
      open={open}
      onOpenChange={handlePopoverOpenChange}
      placement="bottomRight"
      arrow={true}
      styles={{
        body: {
          padding: 0,
          borderRadius: 16,
          maxHeight: '400px',
          overflow: 'hidden',
        },
      }}
    >
      <Badge
        count={notificationCount > 0 ? notificationCount : null}
        size="small"
      >
        <BellOutlined style={{ fontSize: 22, cursor: 'pointer' }} />
      </Badge>
    </Popover>
  );
};

export const AppLayout = ({ children }: AppLayoutProps) => {
  const {
    token: { borderRadius },
  } = theme.useToken();
  const isMobile = useMediaQuery({ maxWidth: 769 });
  const [collapsed, setCollapsed] = useState(true);

  const queryClient = useQueryClient();

  const [navFill, setNavFill] = useState(false);

  const [isLoading, setIsLoading] = useState(false);

  const location = useLocation();

  const navigate = useNavigate();

  const nodeRef = useRef(null);

  const floatBtnRef = useRef(null);

  const [notificationCount, setNotificationCount] = useState(0);
  const [notifications, setNotifications] = useState<NotificationItem[]>([]);

  const [api, contextHolder] = notification.useNotification();

  const [userName, setUsername] = useState<string | null>(null);

  const [isAdmin, setIsAdmin] = useState<boolean>(false);

  const [avatarUrl, setAvatarUrl] = useState<string | null>(null);

  const [activeTab, setActiveTab] = useState<'all' | 'unread'>('all');

  const [currentPage, setCurrentPage] = useState(1);

  const [hasMorePages, setHasMorePages] = useState(true);

  const [isLoadingNotifications, setIsLoadingNotifications] = useState(false);

  const incrementNotification = (payload: any) => {
    setNotificationCount((c) => c + 1);
    setNotifications((prev) => [
      {
        id: payload.id || Date.now().toString(),
        title: payload.title || '',
        message: payload.message || '',
        sentDate: payload.sentDate || new Date().toISOString(),
        notificationType: payload.notificationType ?? 0,
        link: payload.link || '',
        isRead: false,
        time: new Date().toLocaleTimeString(),
      },
      ...prev,
    ]);
  };

  const setUnreadCount = (count: number) => {
    console.log('setUnreadCount called with:', count);
    setNotificationCount(count);
  };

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

        // Cập nhật unreadCount chỉ khi load trang đầu tiên và không có filter
        if (
          response.data.data.unreadCount !== undefined &&
          page === 1 &&
          filterType === undefined
        ) {
          console.log('Setting unreadCount:', response.data.data.unreadCount);
          setUnreadCount(response.data.data.unreadCount);
        }
      }
    } catch (error) {
      console.error('Lỗi khi tải thông báo:', error);
    } finally {
      setIsLoadingNotifications(false);
    }
  };

  const handleTabChange = async (key: string) => {
    const newTab = key as 'all' | 'unread';
    setActiveTab(newTab);
    setCurrentPage(1);
    setNotifications([]);
    setIsLoadingNotifications(true);

    const filterType = newTab === 'unread' ? false : undefined;
    await loadNotifications(1, filterType);

    // Nếu chuyển sang tab chưa đọc, tự động mark as read
    if (newTab === 'unread' && notifications.length > 0) {
      const unreadIds = notifications.filter((n) => !n.isRead).map((n) => n.id);
      if (unreadIds.length > 0) {
        try {
          await axiosInstance.put('/Notifications/update', {
            notificationIds: unreadIds,
            isRead: true,
          });
          console.log('Marked as read:', unreadIds);
        } catch (err) {
          console.error('Cập nhật trạng thái đọc thất bại', err);
        }
      }
    }
  };

  const handleLoadMore = async () => {
    if (hasMorePages && currentPage < 2) {
      // Giới hạn 2 trang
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
            console.log('Marked new notifications as read:', unreadIds);

            // Cập nhật badge
            const currentUnreadCount = notificationCount - unreadIds.length;
            setNotificationCount(Math.max(0, currentUnreadCount));
          } catch (err) {
            console.error('Cập nhật trạng thái đọc thất bại', err);
          }
        }
      }
    }
  };

  const handleViewAll = () => {
    navigate('/notifications');
  };

  const items: MenuProps['items'] = [
    {
      key: 'user-profile-link',
      label: 'Hồ sơ',
      icon: <UserOutlined />,
      onClick: () => {
        navigate(isAdmin ? '/admin/admin-profile' : '/user-profile/details');
      },
    },
    {
      type: 'divider',
    },
    {
      key: 'user-logout-link',
      label: 'Đăng xuất',
      icon: <LogoutOutlined />,
      danger: true,
      onClick: async () => {
        try {
          const response = await axiosInstance.post('/auth/sign-out');

          if (response.data.statusCode === 200) {
            queryClient.clear();
            localStorage.removeItem('accessToken');

            message.success('Đăng xuất thành công!');

            setTimeout(() => {
              navigate('/auth/signin');
            }, 1000);
          }
        } catch (error) {
          message.error('Đăng xuất thất bại.Hãy thử lại!');
          throw error;
        }
      },
    },
  ];

  useEffect(() => {
    async function fetchData() {
      try {
        const [profileRes, notificationsRes] = await Promise.all([
          axiosInstance.get('/auth/profile'),
          axiosInstance.get('/Notifications'),
        ]);
        setUsername(profileRes.data.data.fullName || 'Ẩn danh');

        setAvatarUrl(profileRes.data.data.imageUrl || null);

        setIsAdmin(profileRes.data.data.isAdmin);

        console.log(notificationsRes.data.data.unreadCount);
        if (notificationsRes.data?.data?.unreadCount !== undefined) {
          console.log(
            'Initial unreadCount:',
            notificationsRes.data.data.unreadCount
          );
          setUnreadCount(notificationsRes.data.data.unreadCount);
        }

        await loadNotifications(1);
      } catch (error) {
        console.error(
          'Lỗi khi lấy dữ liệu ví, tên người dùng hoặc thông báo:',
          error
        );
        throw error;
      }
    }

    fetchData();
  }, []);

  useEffect(() => {
    setCollapsed(isMobile);
  }, [isMobile]);

  useEffect(() => {
    window.addEventListener('scroll', () => {
      if (window.scrollY > 5) {
        setNavFill(true);
      } else {
        setNavFill(false);
      }
    });
  }, []);

  useEffect(() => {
    console.log('notificationCount changed:', notificationCount);
  }, [notificationCount]);

  useNotification((payload: any) => {
    if (typeof payload === 'string') {
      incrementNotification({ message: payload, id: Date.now().toString() });
      api.open({
        message: 'Real-time Notification',
        description: payload,
        placement: 'topRight',
      });
      return;
    }
    const currentUserId = getCurrentUserId();
    if (
      !payload.userIds ||
      payload.userIds.length === 0 ||
      (currentUserId && payload.userIds.includes(currentUserId))
    ) {
      incrementNotification(payload); // truyền nguyên payload để lấy đủ id, title, ...
      const typeMap = ['success', 'info', 'warning', 'error'];
      console.log(payload);
      const type = typeMap[payload.notificationType] || 'info';
      (api as any)[type]({
        message: payload.title,
        description: payload.message || '[No message]',
        placement: 'topRight',
      });
    }
  });

  return (
    <NotificationContext.Provider
      value={{
        count: notificationCount,
        increment: incrementNotification,
        notifications,
      }}
    >
      <NProgress isAnimating={isLoading} key={location.key} />
      {contextHolder}
      <Layout style={{ minHeight: '100vh' }}>
        <SideNav
          trigger={null}
          collapsible
          collapsed={collapsed}
          onCollapse={(value) => setCollapsed(value)}
          className="app-sidenav"
        />
        <Layout style={{ paddingLeft: 15 }}>
          <HeaderNav
            className={`app-header ${navFill ? 'app-header-filled' : ''} ${
              collapsed ? 'app-header-collapsed' : 'app-header-expanded'
            }`}
          >
            <Flex align="center">
              <Tooltip title={`${collapsed ? 'Expand' : 'Collapse'} Sidebar`}>
                <Button
                  type="text"
                  icon={
                    collapsed ? <MenuUnfoldOutlined /> : <MenuFoldOutlined />
                  }
                  onClick={() => setCollapsed(!collapsed)}
                  className="sidebar-toggle-btn"
                />
              </Tooltip>
            </Flex>

            <Flex align="center" gap="small">
              <NotificationBell
                notificationCount={notificationCount}
                setNotificationCount={setNotificationCount}
                notifications={notifications}
                setNotifications={setNotifications}
                activeTab={activeTab}
                onTabChange={handleTabChange}
                onLoadMore={handleLoadMore}
                onViewAll={handleViewAll}
                hasMorePages={hasMorePages}
                currentPage={currentPage}
                isLoadingNotifications={isLoadingNotifications}
              />

              <Dropdown menu={{ items }} trigger={['click']}>
                <Flex align="center" gap={8} className="user-dropdown">
                  <span className="user-name">{userName || 'Người dùng'}</span>
                  <img
                    src={
                      avatarUrl?.includes('?')
                        ? `${avatarUrl}&t=${Date.now()}`
                        : `${avatarUrl}?t=${Date.now()}`
                    }
                    onError={(e) => {
                      e.currentTarget.onerror = null;
                      e.currentTarget.src = anonymousAvatar;
                    }}
                    className="user-avatar"
                    style={{ borderRadius, objectFit: 'cover' }}
                  />
                </Flex>
              </Dropdown>
            </Flex>
          </HeaderNav>
          <Content
            className={`app-content ${
              collapsed ? 'app-content-collapsed' : 'app-content-expanded'
            }`}
            style={{
              borderRadius: collapsed ? 0 : borderRadius,
            }}
          >
            <TransitionGroup>
              <SwitchTransition>
                <CSSTransition
                  key={`css-transition-${location.key}`}
                  nodeRef={nodeRef}
                  onEnter={() => {
                    setIsLoading(true);
                  }}
                  onEntered={() => {
                    setIsLoading(false);
                  }}
                  timeout={300}
                  classNames="bottom-to-top"
                  unmountOnExit
                >
                  {() => (
                    <div ref={nodeRef} className="content-wrapper">
                      {children}
                    </div>
                  )}
                </CSSTransition>
              </SwitchTransition>
            </TransitionGroup>
            <div ref={floatBtnRef}>
              <FloatButton.BackTop />
            </div>
          </Content>
        </Layout>
      </Layout>
      <style>{`
@media (max-width: 600px) {
  .notification-popover {
    max-width: 98vw !important;
    min-width: 0 !important;
    width: 100vw !important;
    border-radius: 0 !important;
  }
  .notification-list {
    font-size: 13px;
  }
  .notification-item {
    padding: 6px !important;
  }
}`}</style>
    </NotificationContext.Provider>
  );
};
