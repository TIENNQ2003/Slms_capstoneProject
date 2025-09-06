import React, { useState } from 'react';
import { Tabs } from 'antd';
import { Area, TinyArea } from '@ant-design/plots';
import { useQuery } from '@tanstack/react-query';
import axiosInstance from '../../../configs/AxiosConfig';
import { useFilterContext } from '../MaterialComponent/StatisticFilterContext';

const { TabPane } = Tabs;

const sentimentLabelMap: Record<number, string> = {
  0: 'Positive',
  1: 'Negative',
  2: 'Neutral',
};

const sentimentColorMap: Record<string, string> = {
  Negative: '#f44336', // Red
  Neutral: '#4a4a4a', // Grey
  Positive: '#4caf50', // Green
};

const totalColor = '#2196f3'; // Blue

const sentimentLabelViMap: Record<string, string> = {
  Positive: 'Tích cực',
  Negative: 'Tiêu cực',
  Neutral: 'Trung lập',
  Total: 'Tất cả',
};

export default function PostSentimentStackedAreaChart() {
  const [filterSentiment, setFilterSentiment] = useState<string>('all');
  const { filter } = useFilterContext();

  const { data = [], isLoading } = useQuery({
    queryKey: ['post-sentiment-by-date', filter],
    queryFn: async () => {
      const res = await axiosInstance.get(
        '/Statistics/post-sentiment-by-date',
        { params: filter }
      );
      const result = res.data?.data?.data;
      return Array.isArray(result) ? result : [];
    },
  });

  const xLabels: string[] = [];
  const seriesData: Record<string, number[]> = {
    Total: [],
    Negative: [],
    Neutral: [],
    Positive: [],
  };

  if (Array.isArray(data)) {
    data.forEach((item: any) => {
      if (item && item.date) {
        xLabels.push(new Date(item.date).toLocaleDateString());

        const counts: Record<string, number> = {
          Negative: 0,
          Neutral: 0,
          Positive: 0,
        };

        if (Array.isArray(item.sentiments)) {
          item.sentiments.forEach((s: any) => {
            if (
              s &&
              typeof s.sentimentType === 'number' &&
              typeof s.totalPosts === 'number'
            ) {
              const label = sentimentLabelMap[s.sentimentType];
              if (label) {
                counts[label] = s.totalPosts;
              }
            }
          });
        }

        seriesData.Total.push(
          typeof item.totalPostByDate === 'number' ? item.totalPostByDate : 0
        );
        seriesData.Negative.push(counts.Negative);
        seriesData.Neutral.push(counts.Neutral);
        seriesData.Positive.push(counts.Positive);
      }
    });
  }

  const buildAreaConfig = () => {
    const chartData: { date: string; value: number; type: string }[] = [];

    if (filterSentiment === 'all') {
      ['Negative', 'Neutral', 'Positive'].forEach((sentiment) => {
        (seriesData[sentiment] || []).forEach((v, i) => {
          chartData.push({
            date: xLabels[i],
            value: v,
            type: sentimentLabelViMap[sentiment] || sentiment,
          });
        });
      });
    } else if (filterSentiment === 'total') {
      (seriesData.Total || []).forEach((v, i) => {
        chartData.push({
          date: xLabels[i],
          value: v,
          type: sentimentLabelViMap['Total'],
        });
      });
    } else {
      const targetKey =
        filterSentiment.charAt(0).toUpperCase() + filterSentiment.slice(1);
      (seriesData[targetKey] || []).forEach((v, i) => {
        chartData.push({
          date: xLabels[i],
          value: v,
          type: sentimentLabelViMap[targetKey] || targetKey,
        });
      });
    }

    return {
      data: chartData,
      isStack: filterSentiment === 'all',
      xField: 'date',
      yField: 'value',
      seriesField: 'type',
      smooth: true,
      animation: false,
      areaStyle: { fillOpacity: 0.15 },
      color: (datum: any) => {
        const type = datum.type;
        if (type === sentimentLabelViMap['Total']) return totalColor;
        const eng = Object.keys(sentimentLabelViMap).find(
          (k) => sentimentLabelViMap[k] === type
        ) as string;
        return sentimentColorMap[eng] || '#ccc';
      },
      legend: { position: 'top' as const },
    };
  };

  const sparklineConfig = (dataArr: number[], color: string) => ({
    height: 40,
    autoFit: true,
    data: dataArr,
    smooth: true,
    lineStyle: { stroke: color },
    areaStyle: { fill: color, fillOpacity: 0.15 },
  });

  return (
    <div style={{ background: '#fff', padding: 20, borderRadius: 12 }}>
      <Tabs activeKey={filterSentiment} onChange={setFilterSentiment}>
        <TabPane tab="So sánh" key="all" />
        <TabPane tab="Tất cả" key="total" />
        <TabPane tab="Tích cực" key="positive" />
        <TabPane tab="Trung lập" key="neutral" />
        <TabPane tab="Tiêu cực" key="negative" />
      </Tabs>

      {!isLoading && <Area {...buildAreaConfig()} />}

      {/* Sparkline cho từng series */}
      {filterSentiment === 'all' && (
        <div style={{ display: 'flex', gap: 16, marginTop: 20 }}>
          {['Positive', 'Neutral', 'Negative'].map((s) => (
            <div key={s} style={{ flex: 1 }}>
              <div style={{ fontSize: 12, fontWeight: 500, marginBottom: 4 }}>
                {sentimentLabelViMap[s]}
              </div>
              <TinyArea
                {...sparklineConfig(seriesData[s], sentimentColorMap[s])}
              />
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
