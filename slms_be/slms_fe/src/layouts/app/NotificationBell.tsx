import { Badge, Popover } from 'antd';
import { BellOutlined } from '@ant-design/icons';

import { useState } from 'react';
import { useNotificationContext } from '../../hooks/useNotificationContext';

export const NotificationBell = () => {
  const { count, notifications } = useNotificationContext();
  const [open, setOpen] = useState(false);

  console.log(
    'NotificationBell - count:',
    count,
    'notifications:',
    notifications
  );

  const content = (
    <div style={{ width: 340, maxHeight: 420, overflowY: 'auto' }}>
      {notifications.length === 0 ? (
        <div style={{ padding: 28, textAlign: 'center', color: '#bbb' }}>
          🔔 Chưa có thông báo nào
        </div>
      ) : (
        <div>
          {notifications.map((item, idx) => (
            <div
              key={item.id || idx}
              style={{
                padding: 12,
                borderBottom: '1px solid #f0f0f0',
                backgroundColor: item.isRead ? '#fff' : '#f0f8ff',
                cursor: 'pointer',
              }}
              onClick={() => {
                // TODO: Có thể thêm logic mark as read hoặc navigate
                console.log('Click notification:', item);
              }}
            >
              <div style={{ fontWeight: item.isRead ? 'normal' : 'bold' }}>
                {item.title}
              </div>
              <div
                style={{
                  fontSize: '12px',
                  color: '#666',
                  marginTop: '4px',
                }}
              >
                {item.message}
              </div>
              <small
                style={{
                  color: '#999',
                  fontSize: '10px',
                  display: 'block',
                  marginTop: '4px',
                }}
              >
                {item.time}
              </small>
            </div>
          ))}
          <div
            style={{
              padding: '12px',
              textAlign: 'center',
              borderTop: '1px solid #f0f0f0',
              backgroundColor: '#fafafa',
              marginTop: '8px',
              position: 'relative',
              zIndex: 1000,
            }}
          >
            <span
              style={{
                color: '#1890ff !important',
                cursor: 'pointer',
                fontSize: '14px',
                fontWeight: '500',
                display: 'inline-block',
                padding: '4px 8px',
              }}
              onClick={() => {
                console.log('Xem tất cả notifications');
                setOpen(false);
              }}
            >
              Xem tất cả ({notifications.length})
            </span>
          </div>
        </div>
      )}
    </div>
  );

  return (
    <Popover
      content={content}
      trigger="click"
      open={open}
      onOpenChange={setOpen}
    >
      <Badge count={count} size="small">
        <BellOutlined style={{ fontSize: 22, cursor: 'pointer' }} />
      </Badge>
    </Popover>
  );
};
