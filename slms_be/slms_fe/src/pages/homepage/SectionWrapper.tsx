import React, { ReactNode } from 'react';
import { Typography } from 'antd';

const { Title, Paragraph } = Typography;

interface SectionWrapperProps {
  className?: string;
  title: string;
  description: string;
  children: ReactNode;
  titleLevel?: 1 | 2 | 3 | 4 | 5;
}

export const SectionWrapper: React.FC<SectionWrapperProps> = ({
  className = '',
  title,
  description,
  children,
  titleLevel = 3,
}) => {
  return (
    <section className={`section ${className}`}>
      <div className="features-text">
        <Title
          level={titleLevel}
          className="features-text-title"
          style={{
            color: '#fff',
            fontFamily: 'Segoe UI, sans-serif',
          }}
        >
          {title}
        </Title>
        <Paragraph
          style={{
            color: 'black',
            fontSize: '17px',
            fontFamily: 'Segoe UI, sans-serif',
          }}
        >
          {description}
        </Paragraph>
      </div>
      {children}
    </section>
  );
};
