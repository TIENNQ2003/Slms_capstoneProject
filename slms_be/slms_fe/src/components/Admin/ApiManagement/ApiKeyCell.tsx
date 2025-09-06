// components/Admin/ApiManagement/ApiKeyCell.tsx
import React from 'react';

const ApiKeyCell: React.FC<{ apiKey: string; visible: boolean }> = ({
  apiKey,
  visible,
}) => {
  if (!apiKey) return <span>[Không có API key]</span>;

  if (visible) return <span>{apiKey}</span>;

  const masked =
    apiKey.length < 4
      ? '*'.repeat(apiKey.length)
      : `${apiKey.slice(0, 4)}${'*'.repeat(apiKey.length - 4)}`;

  return <span>{masked}</span>;
};

export default ApiKeyCell;
