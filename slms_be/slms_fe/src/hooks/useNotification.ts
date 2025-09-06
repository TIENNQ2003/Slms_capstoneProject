import { useEffect } from 'react';
import signalRService from '../services/signalrService';

interface IReceiveNotification {
  statusCode: number;
  message: string;
  title: string;
  messageCode: string;
  userIds: string[];
  data: any;
}

export function useNotification(onMessage: (msg: string) => void) {
  useEffect(() => {
    const unsubscribe = signalRService.subscribe(
      'ReceiveNotification',
      onMessage
    );
    return () => {
      unsubscribe();
    };
  }, [onMessage]);
}

// export function useNotificationCrawling(onMessage: (msg: string) => void) {
//   useEffect(() => {
//     const unsubscribe = signalRService.subscribe(
//       'CrawlingNotification',
//       onMessage
//     );
//     return () => {
//       unsubscribe();
//     };
//   }, [onMessage]);
// }

export const useNotificationCrawling = (
  callback: (notification: string | IReceiveNotification) => void
) => {
  useEffect(() => {
    // Lắng nghe event ReceiveNotification mới
    const unsubscribeReceiveNotification = signalRService.subscribe(
      'ReceiveNotification',
      (notification: IReceiveNotification) => {
        // Chỉ xử lý notification có messageCode là 'CrawlingStatus'
        if (notification?.messageCode === 'CrawlingStatus') {
          console.log(">>>>>>>>>>", notification);
          callback(notification);
        }
      }
    );

    // Giữ lại backward compatibility với CrawlingNotification
    // const unsubscribeCrawlingNotification = signalRService.subscribe(
    //   'CrawlingNotification',
    //   callback
    // );

    return () => {
      unsubscribeReceiveNotification();
      // unsubscribeCrawlingNotification();
    };
  }, [callback]);
};

export const useNotificationGeneral = (
  callback: (notification: string | IReceiveNotification) => void
) => {
  useEffect(() => {
    const unsubscribe = signalRService.subscribe(
      'ReceiveNotification',
      callback
    );
    return () => {
      unsubscribe();
    };
  }, [callback]);
};
