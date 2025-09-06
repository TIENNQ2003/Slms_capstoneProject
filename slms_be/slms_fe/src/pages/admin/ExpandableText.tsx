import React, { useState } from 'react';
import { Button } from 'antd';

interface Props {
  text: string;
  maxWords?: number;
  wordsPerLine?: number;
}

const wrapTextByWords = (text: string, wordsPerLine: number) => {
  const words = text.trim().split(/\s+/);

  const lines = [];

  for (let i = 0; i < words.length; i += wordsPerLine) {
    lines.push(words.slice(i, i + wordsPerLine).join(' '));
  }
  return lines.join('\n');
};

export const ExpandableText: React.FC<Props> = ({
  text,
  maxWords = 35,
  wordsPerLine = 5,
}) => {
  const [expanded, setExpanded] = useState(false);

  const wordCount = text.trim().split(/\s+/).length;

  const displayText =
    expanded || wordCount <= maxWords
      ? text
      : text.trim().split(/\s+/).slice(0, maxWords).join(' ') + '...';

  const wrappedText = wrapTextByWords(displayText, wordsPerLine);

  return (
    <div style={{ whiteSpace: 'pre-wrap' }}>
      {wrappedText}
      {wordCount > maxWords && (
        <Button
          type="link"
          onClick={() => setExpanded((prev) => !prev)}
          style={{ padding: 0 }}
        >
          {expanded ? 'Ẩn bớt' : 'Xem thêm'}
        </Button>
      )}
    </div>
  );
};
