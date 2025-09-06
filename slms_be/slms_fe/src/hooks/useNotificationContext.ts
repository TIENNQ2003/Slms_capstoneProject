import { useContext } from 'react';
import { NotificationContext } from '../context/NotificationContex';

export const useNotificationContext = () => useContext(NotificationContext);

// ---- debounce.ts ----
export function debounce(func: Function, wait: number) {
  let timeout: NodeJS.Timeout;
  return (...args: any[]) => {
    clearTimeout(timeout);
    timeout = setTimeout(() => func(...args), wait);
  };
}
