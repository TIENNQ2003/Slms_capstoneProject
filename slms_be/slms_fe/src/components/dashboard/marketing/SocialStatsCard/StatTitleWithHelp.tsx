import React from 'react';
import { Tooltip } from 'antd';
import { QuestionCircleOutlined } from '@ant-design/icons';

interface StatTitleWithHelpProps {
  label: string;
  helpText: string;
}

const StatTitleWithHelp: React.FC<StatTitleWithHelpProps> = ({
  label,
  helpText,
}) => {
  return (
    <div style={{ display: 'flex', alignItems: 'center', gap: 6 }}>
      <span>{label}</span>
      <Tooltip title={helpText} overlayStyle={{ maxWidth: 300 }}>
        <QuestionCircleOutlined
          style={{ fontSize: 14, color: '#999', cursor: 'pointer' }}
        />
      </Tooltip>
    </div>
  );
};

export default StatTitleWithHelp;
