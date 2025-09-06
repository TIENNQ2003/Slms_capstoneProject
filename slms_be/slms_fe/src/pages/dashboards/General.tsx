import { FilterProvider } from '../../components/Statistics/MaterialComponent/StatisticFilterContext';
import OverviewStatisticPage from '../../components/Statistics/PlatformComponent/OverviewStatisticPage';

export const DefaultDashboardPage = () => {
  return (
    <div>
      <FilterProvider>
        <OverviewStatisticPage />
      </FilterProvider>
    </div>
  );
};
