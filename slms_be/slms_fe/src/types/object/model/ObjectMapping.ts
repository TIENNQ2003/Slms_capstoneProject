export const ObjectPlatformLabels: Record<number, string> = {
  0: 'Facebook',
  1: 'Tiktok',
  2: 'Youtube',
  3: 'Website',
};

export const ObjectTypeLabels: Record<string, string> = {
  User: 'Người dùng',
  Page: 'Trang',
  Group: 'Nhóm',
};

export const ObjectTypeMeta: Record<string, { label: string; color: string }> =
  {
    User: { label: 'Người dùng', color: '#6c757d' }, // xám
    Page: { label: 'Trang', color: '#0d6efd' }, // xanh nước biển
    Group: { label: 'Nhóm', color: '#20c997' }, // xanh ngọc
  };
