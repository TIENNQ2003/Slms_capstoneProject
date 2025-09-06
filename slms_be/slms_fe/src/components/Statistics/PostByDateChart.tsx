import React, { useEffect, useRef, useState } from 'react';
import ReactECharts from 'echarts-for-react';
import { Modal, Spin } from 'antd';
import AutoAwesomeIcon from '@mui/icons-material/AutoAwesome';
import axiosInstance from '../../configs/AxiosConfig';

interface ApiResponse {
  statusCode: string;
  message: string;
  data: {
    date: string;
    totalPosts: number;
  }[];
}

export const PostsByDateChart: React.FC = () => {
  const [chartOption, setChartOption] = useState<any>(null);

  const [loading, setLoading] = useState<boolean>(false);

  const [aiModalVisible, setAiModalVisible] = useState<boolean>(false);

  const [aiAnalysis, setAiAnalysis] = useState<string>('');

  const [chartImage, setChartImage] = useState<string>('');

  const chartRef = useRef<any>(null);

  useEffect(() => {
    const fetchData = async () => {
      try {
        const response = await axiosInstance.get<ApiResponse>(
          '/Statistics/posts-by-date'
        );

        const apiData = response.data.data;

        const categories = apiData.map((item) => item.date.substring(0, 10));

        const data = apiData.map((item) => item.totalPosts);

        const option = {
          backgroundColor: '#ffffff',
          tooltip: {
            trigger: 'axis',
            backgroundColor: 'rgba(50, 50, 50, 0.95)',
            borderColor: '#4285F4',
            borderWidth: 1,
            textStyle: { color: '#ffffff', fontSize: 12 },
            axisPointer: {
              type: 'cross',
              crossStyle: { color: '#4285F4', opacity: 0.6 },
            },
            formatter: function (params: any) {
              const point = params[0];
              return `
                <div style="padding: 8px;">
                  <div style="font-weight: bold; margin-bottom: 4px;">📅 ${point.axisValue}</div>
                  <div style="color: #4285F4;">📝 Số bài viết: <strong>${point.value}</strong></div>
                </div>
              `;
            },
          },
          xAxis: {
            type: 'category',
            data: categories,
            axisLine: { lineStyle: { color: '#e0e0e0', width: 2 } },
            axisTick: { lineStyle: { color: '#e0e0e0' } },
            axisLabel: { color: '#666666', fontSize: 11, fontWeight: '500' },
          },
          yAxis: {
            type: 'value',
            axisLine: { show: false },
            axisTick: { show: false },
            axisLabel: { color: '#666666', fontSize: 11, fontWeight: '500' },
            splitLine: { lineStyle: { color: '#f0f0f0', type: 'dashed' } },
          },
          series: [
            {
              name: 'Số lượng bài viết',
              type: 'line',
              data: data,
              smooth: true,
              symbol: 'circle',
              symbolSize: 6,
              lineStyle: {
                width: 3,
                color: {
                  type: 'linear',
                  x: 0,
                  y: 0,
                  x2: 1,
                  y2: 0,
                  colorStops: [
                    { offset: 0, color: '#4285F4' },
                    { offset: 0.5, color: '#34A853' },
                    { offset: 1, color: '#FBBC04' },
                  ],
                },
              },
              itemStyle: {
                color: '#4285F4',
                borderColor: '#ffffff',
                borderWidth: 2,
              },
              areaStyle: {
                color: {
                  type: 'linear',
                  x: 0,
                  y: 0,
                  x2: 0,
                  y2: 1,
                  colorStops: [
                    { offset: 0, color: 'rgba(66, 133, 244, 0.3)' },
                    { offset: 1, color: 'rgba(66, 133, 244, 0.05)' },
                  ],
                },
              },
            },
          ],
          title: {
            text: 'Thống kê số bài viết theo ngày',
            left: 'center',
            top: '2%',
            textStyle: { fontSize: 18, fontWeight: 'bold', color: '#2c3e50' },
          },
          toolbox: {
            top: '8%',
            right: '3%',
            feature: {
              saveAsImage: { title: 'Lưu ảnh', backgroundColor: '#ffffff' },
              dataView: { title: 'Xem dữ liệu', readOnly: true },
              magicType: {
                type: ['line', 'bar'],
                title: { line: 'Biểu đồ đường', bar: 'Biểu đồ cột' },
              },
              restore: { title: 'Khôi phục' },
            },
            iconStyle: { borderColor: '#4285F4' },
            emphasis: { iconStyle: { borderColor: '#1a73e8' } },
          },
          legend: {
            data: ['Số lượng bài viết'],
            top: '8%',
            left: '3%',
            textStyle: { color: '#666666', fontSize: 12 },
          },
          grid: {
            top: '18%',
            left: '5%',
            right: '5%',
            bottom: '8%',
            containLabel: true,
          },
        };

        setChartOption(option);
      } catch (error) {
        console.error('Error fetching data', error);
      }
    };

    fetchData();
  }, []);

  const handleAiAnalysis = async () => {
    if (!chartRef.current) return;
    setLoading(true);
    try {
      const echartsInstance = chartRef.current.getEchartsInstance();
      const imageBase64 = echartsInstance.getDataURL({
        type: 'png',
        pixelRatio: 2,
        backgroundColor: '#fff',
      });
      setChartImage(imageBase64);
      const textAnalysis = generateFakeAnalysis();
      setAiAnalysis(textAnalysis);
      setAiModalVisible(true);
    } catch (error) {
      console.error('AI Analysis Error', error);
    } finally {
      setLoading(false);
    }
  };

  const generateFakeAnalysis = (): string => {
    return `📊 Dữ liệu cho thấy sự tăng trưởng đáng chú ý vào ngày có lượng post cao nhất. 
Số bài viết cao nhất đạt vào ${chartOption.xAxis.data.reduce(
      (maxDate: string, date: string, index: number) =>
        chartOption.series[0].data[index] >
        (chartOption.series[0].data[chartOption.xAxis.data.indexOf(maxDate)] ??
          0)
          ? date
          : maxDate,
      chartOption.xAxis.data[0]
    )}.`;
  };

  return (
    <>
      <style>
        {`
          .chart-container {
            position: relative;
            background: linear-gradient(135deg, #f5f7fa 0%, #c3cfe2 100%);
            border-radius: 16px;
            padding: 20px;
            box-shadow: 0 10px 30px rgba(0, 0, 0, 0.1);
            overflow: hidden;
          }

          .chart-container::before {
            content: '';
            position: absolute;
            top: 0;
            left: 0;
            right: 0;
            height: 4px;
            background: linear-gradient(90deg, #4285F4, #34A853, #FBBC04, #EA4335);
            border-radius: 16px 16px 0 0;
          }

          .chart-wrapper {
            background: rgba(255, 255, 255, 0.95);
            border-radius: 12px;
            padding: 16px;
            box-shadow: 0 4px 20px rgba(0, 0, 0, 0.05);
          }

          .ai-analysis-button {
            position: absolute;
            top: 30px;
            right: 30px;
            width: 52px;
            height: 52px;
            border: none;
            border-radius: 50%;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            cursor: pointer;
            transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
            box-shadow: 0 6px 20px rgba(102, 126, 234, 0.3);
            display: flex;
            align-items: center;
            justify-content: center;
            z-index: 10;
          }

          .ai-analysis-button:hover {
            transform: translateY(-2px) scale(1.05);
            box-shadow: 0 8px 25px rgba(102, 126, 234, 0.4);
            background: linear-gradient(135deg, #764ba2 0%, #667eea 100%);
          }

          .loading-spinner {
            display: flex;
            flex-direction: column;
            align-items: center;
            justify-content: center;
            height: 400px;
            background: linear-gradient(135deg, #f5f7fa 0%, #c3cfe2 100%);
            border-radius: 16px;
          }

          .loading-text {
            margin-top: 16px;
            color: #666666;
            font-size: 16px;
            font-weight: 500;
          }

          .modal-content {
            display: flex;
            gap: 24px;
            margin-top: 16px;
          }

          .chart-image {
            width: 100%;
            border-radius: 12px;
            box-shadow: 0 4px 16px rgba(0, 0, 0, 0.1);
            border: 1px solid #e0e0e0;
          }

          .analysis-section {
            flex: 1;
            max-height: 400px;
            overflow-y: auto;
            padding: 20px;
            background: linear-gradient(135deg, #f8f9ff 0%, #f0f4ff 100%);
            border-radius: 12px;
            border: 1px solid #e6f0ff;
          }

          .analysis-text {
            white-space: pre-line;
            color: #2c3e50;
            font-size: 14px;
            line-height: 1.6;
          }

          .modal-header {
            background: linear-gradient(90deg, #4285F4, #34A853);
            color: white;
            padding: 16px 24px;
            margin: -16px -24px 16px -24px;
            border-radius: 8px 8px 0 0;
          }
        `}
      </style>

      <div className="chart-container">
        {chartOption ? (
          <div className="chart-wrapper">
            <ReactECharts
              ref={chartRef}
              option={chartOption}
              style={{ height: '400px', width: '100%' }}
            />

            <button
              className="ai-analysis-button"
              onClick={handleAiAnalysis}
              disabled={loading}
            >
              {loading ? (
                <Spin size="small" />
              ) : (
                <AutoAwesomeIcon style={{ color: 'white', fontSize: 24 }} />
              )}
            </button>
          </div>
        ) : (
          <div className="loading-spinner">
            <Spin size="large" />
            <div className="loading-text">Đang tải dữ liệu...</div>
          </div>
        )}

        <Modal
          title={null}
          open={aiModalVisible}
          onCancel={() => setAiModalVisible(false)}
          footer={null}
          width={900}
          className="ai-analysis-modal"
        >
          <div className="modal-header">
            <h3>🤖 AI Phân Tích Biểu Đồ</h3>
          </div>

          <div className="modal-content">
            <div style={{ flex: 1 }}>
              <h4>📊 Biểu đồ gốc</h4>
              <img
                src={chartImage}
                alt="Chart Snapshot"
                className="chart-image"
              />
            </div>

            <div className="analysis-section">
              <h4>🔍 Phân tích AI</h4>
              <div className="analysis-text">{aiAnalysis}</div>
            </div>
          </div>
        </Modal>
      </div>
    </>
  );
};
