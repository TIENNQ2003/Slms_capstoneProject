import React, { useState } from 'react';
import { useNotification } from '../hooks/useNotification';

const NotificationDemo: React.FC = () => {
  const [messages, setMessages] = useState<string[]>([]);

  useNotification((msg) => {
    setMessages((prev) => [msg, ...prev]);
  });

  return (
    <div style={{ padding: 16, background: '#f5f5f5', borderRadius: 8 }}>
      <h3>Real-time Notifications</h3>
      <ul>
        {messages.map((msg, idx) => (
          <li key={idx}>{msg}</li>
        ))}
      </ul>
    </div>
  );
};

export default NotificationDemo;
