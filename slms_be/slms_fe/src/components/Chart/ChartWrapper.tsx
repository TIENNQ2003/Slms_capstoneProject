import React, { useEffect, useRef } from 'react';
import html2canvas from 'html2canvas';

interface ChartWrapperProps {
  title: string;
  renderChart: (ref: React.RefObject<HTMLDivElement>) => React.ReactNode;
  onCapture: (imageData: string) => void;
}

const ChartWrapper: React.FC<ChartWrapperProps> = ({
  title,
  renderChart,
  onCapture,
}) => {
  const chartRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    const captureChart = async () => {
      if (chartRef.current) {
        try {
          // Wait a bit for the chart to fully render
          await new Promise((resolve) => setTimeout(resolve, 10000));

          const canvas = await html2canvas(chartRef.current, {
            backgroundColor: '#ffffff',
            scale: 2,
            logging: false,
            useCORS: true,
          });

          const imageData = canvas.toDataURL('image/png');
          onCapture(imageData);
        } catch (error) {
          console.error('Error capturing chart:', error);
          throw error;
        }
      }
    };

    // Capture after component mounts and renders
    const timer = setTimeout(captureChart, 7000);

    return () => clearTimeout(timer);
  }, [onCapture]);

  return (
    <div>
      <h3>{title}</h3>
      {renderChart(chartRef)}
    </div>
  );
};

export default ChartWrapper;
