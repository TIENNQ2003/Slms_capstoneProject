// import React from 'react';
// import WordCloud from 'react-wordcloud';
// import { Card, Spin, Empty } from 'antd';
// import axiosInstance from '../../../configs/AxiosConfig';
// import { useQuery } from '@tanstack/react-query';
// import { useFilterContext } from '../MaterialComponent/StatisticFilterContext';

// interface WordCloudItem {
//   text: string;
//   value: number;
// }

// export const WordCloudByTopic: React.FC = () => {
//   const { filter } = useFilterContext();

//   const {
//     data: words = [],
//     isLoading,
//     isError,
//   } = useQuery<WordCloudItem[]>({
//     queryKey: ['word-cloud-by-topic', filter], // ✅ khóa query theo filter để cache đúng
//     queryFn: async () => {
//       const res = await axiosInstance.get('/Statistics/word-cloud-by-topic', {
//         params: filter,
//       });
//       return res.data.data || [];
//     },
//   });

//   const options = {
//     rotations: 2,
//     rotationAngles: [-45, 0],
//     fontSizes: [16, 50],
//     enableTooltip: true,
//     deterministic: true,
//     scale: 'sqrt',
//   };

//   return (
//     <Card title="Từ khóa thảo luận phổ biến" style={{ borderRadius: 12 }}>
//       {isLoading ? (
//         <Spin />
//       ) : isError ? (
//         <Empty description="Lỗi khi tải dữ liệu" />
//       ) : words.length === 0 ? (
//         <Empty description="Không có dữ liệu" />
//       ) : (
//         <div style={{ height: 400 }}>
//           <WordCloud options={options} words={words} />
//         </div>
//       )}
//     </Card>
//   );
// };

import React, { useEffect, useLayoutEffect, useRef, useState } from 'react';
import { Card, Spin, Empty } from 'antd';
import axiosInstance from '../../../configs/AxiosConfig';
import { useFilterContext } from '../MaterialComponent/StatisticFilterContext';
import { WordCloud } from '@antv/g2plot';

interface WordCloudItem {
  text: string;
  value: number;
}

export const WordCloudByTopic: React.FC = () => {
  const { filter } = useFilterContext();
  const containerRef = useRef<HTMLDivElement>(null);
  const chartRef = useRef<WordCloud | null>(null);

  const [words, setWords] = useState<WordCloudItem[]>([]);
  const [isLoading, setIsLoading] = useState<boolean>(false);
  const [isError, setIsError] = useState<boolean>(false);

  useEffect(() => {
    const fetchData = async () => {
      setIsLoading(true);
      setIsError(false);
      try {
        const res = await axiosInstance.get('/Statistics/word-cloud-by-topic', {
          params: filter,
        });
        setWords(res.data.data || []);
      } catch (error) {
        console.error('Error fetching word cloud data:', error);
        setIsError(true);
      } finally {
        setIsLoading(false);
      }
    };

    fetchData();
  }, [filter]);

  useLayoutEffect(() => {
    if (!containerRef.current || words.length === 0) return;

    const frame = requestAnimationFrame(() => {
      if (!containerRef.current) return;

      if (chartRef.current) {
        chartRef.current.destroy();
      }

      const chart = new WordCloud(containerRef.current, {
        data: words,
        wordField: 'text',
        weightField: 'value',
        colorField: 'text',
        wordStyle: {
          fontFamily: 'Verdana',
          fontSize: [16, 60],
        },
        random: () => 0.5,
      });

      chart.render();
      chartRef.current = chart;
    });

    return () => {
      cancelAnimationFrame(frame);
      // chartRef.current?.destroy();
    };
  }, [words]);
  return (
    <Card title="Từ khóa thảo luận phổ biến" style={{ borderRadius: 12 }}>
      {isLoading ? (
        <Spin />
      ) : isError ? (
        <Empty description="Lỗi khi tải dữ liệu" />
      ) : words.length === 0 ? (
        <Empty description="Không có dữ liệu" />
      ) : null}

      {/* Luôn giữ DOM element tồn tại, ẩn/hiện bằng CSS */}
      <div
        ref={containerRef}
        style={{
          height: 400,
          marginTop: 16,
          display:
            words.length > 0 && !isLoading && !isError ? 'block' : 'none',
        }}
      />
    </Card>
  );
};
