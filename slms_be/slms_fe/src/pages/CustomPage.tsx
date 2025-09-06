import { Button } from 'antd';
import { useContext, useRef, useState, useEffect } from 'react';

import { notification } from 'antd';
import { useNotification } from '../hooks/useNotification';
import { decodeJwt, getCurrentUserId } from '../services/authService';
import { NotificationContext } from '../context/NotificationContex';

const CustomPage = () => {
  const { increment } = useContext(NotificationContext);
  const clickCount = useRef(0);
  const [api, contextHolder] = notification.useNotification();
  const [messages, setMessages] = useState<string[]>([]);

  // Log user info from token on mount
  useEffect(() => {
    const userId = getCurrentUserId();
    console.log('Current userId:', userId);
  }, []);

  // Nhận notification real time từ SignalR
  useNotification((msg: any) => {
    const displayMsg =
      typeof msg === 'string'
        ? msg
        : msg && msg.message
          ? msg.message
          : '[No message]';
    setMessages((prev) => [displayMsg, ...prev]);
    api.open({
      message: 'Real-time Notification',
      description: displayMsg,
      placement: 'topRight',
    });
  });

  const handleClick = () => {
    clickCount.current++;
    const msg = `Bạn vừa click vào button trên trang CustomPage! (Lần ${clickCount.current})`;
    increment(msg);
    api.open({
      message: 'Button Clicked',
      description: msg,
      placement: 'topRight',
    });
  };

  return (
    <div style={{ padding: 24 }}>
      {contextHolder}
      <Button type="primary" onClick={handleClick}>
        Click me!
      </Button>
      <div style={{ marginTop: 24 }}>
        <h3>Real-time Notifications</h3>
        <ul>
          {messages.map((msg, idx) => (
            <li key={idx}>{msg}</li>
          ))}
        </ul>
      </div>
    </div>
  );
};

export default CustomPage;
