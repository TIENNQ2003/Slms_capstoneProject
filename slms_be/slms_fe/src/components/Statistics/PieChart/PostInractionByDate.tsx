import { useEffect, useState } from 'react';
import dayjs, { Dayjs } from 'dayjs';

import { InteractionData } from '../../../types/statistic/interface/statistic.interface';
import { ReusablePieChart } from '../ReusableChartComponent/ReusablePieChart';
import { useFilterContext } from '../MaterialComponent/StatisticFilterContext';

export default function PostInteractionByDatePieChart() {
  const [apiUrl, setApiUrl] = useState<string>('');

  const { filter } = useFilterContext();
  useEffect(() => {
    if (filter.fromDate && filter.toDate) {
      const queryParams = new URLSearchParams();

      queryParams.append('FromDate', filter.fromDate);
      queryParams.append('ToDate', filter.toDate);

      if (filter.topicId) {
        queryParams.append('topicId', filter.topicId);
      }

      setApiUrl(
        `/Statistics/post-interactions-by-date?${queryParams.toString()}`
      );
    }
  }, [filter]);

  const dataMapper = (data: InteractionData[] | null | undefined) => {
    const safeData = Array.isArray(data) ? data : [];

    const totalReactions = safeData.reduce(
      (sum, item) => sum + (item.totalReactions || 0),
      0
    );
    const totalComments = safeData.reduce(
      (sum, item) => sum + (item.totalComments || 0),
      0
    );
    const totalReshares = safeData.reduce(
      (sum, item) => sum + (item.totalReshares || 0),
      0
    );

    const totalAll = totalReactions + totalComments + totalReshares;

    const percent = (count: number) =>
      totalAll === 0 ? 0 : parseFloat(((count / totalAll) * 100).toFixed(2));

    return [
      {
        label: `Lượt Thích: ${totalReactions.toLocaleString()} (${percent(
          totalReactions
        )}%)`,
        value: totalReactions,
      },
      {
        label: `Bình Luận: ${totalComments.toLocaleString()} (${percent(
          totalComments
        )}%)`,
        value: totalComments,
      },
      {
        label: `Chia Sẻ: ${totalReshares.toLocaleString()} (${percent(
          totalReshares
        )}%)`,
        value: totalReshares,
      },
    ];
  };

  return (
    <div
      style={{
        fontWeight: '500',
        fontSize: '14px',
      }}
    >
      {apiUrl && (
        <ReusablePieChart<InteractionData>
          apiUrl={apiUrl}
          title="Tỷ lệ tương tác"
          dataMapper={dataMapper}
        />
      )}
    </div>
  );
}
