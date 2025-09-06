import { createContext } from 'react';

export type NotificationItem = {
  id: string;
  title: string;
  message: string;
  sentDate: string;
  notificationType: number;
  link: string;
  isRead: boolean;
  time: string; // để hiển thị thời gian
};

export const NotificationContext = createContext<{
  count: number;
  increment: (message?: string) => void;
  notifications: NotificationItem[];
  setNotifications: (notifications: NotificationItem[]) => void;
  setUnreadCount: (count: number) => void;
}>({
  count: 0,
  increment: () => {},
  notifications: [],
  setNotifications: () => {},
  setUnreadCount: () => {},
});
