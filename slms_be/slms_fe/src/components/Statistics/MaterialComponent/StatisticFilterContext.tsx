import { createContext, useContext, useState } from 'react';
import { StatisticFilter } from '../../../types/statistic/interface/statistic.interface';

export const FilterContext = createContext<{
  filter: StatisticFilter;
  setFilter: React.Dispatch<React.SetStateAction<StatisticFilter>>;
} | null>(null);

// export const FilterProvider: React.FC<{ children: React.ReactNode }> = ({
//   children,
// }) => {
//   const [filter, setFilter] = useState<StatisticFilter>({
//     fromDate: null,
//     toDate: null,
//     topicId: null,
//     topicName: null,
//   });
//   return (
//     <FilterContext.Provider value={{ filter, setFilter }}>
//       {children}
//     </FilterContext.Provider>
//   );
// };

export const FilterProvider: React.FC<{
  children: React.ReactNode;
  initialFilter?: StatisticFilter;
}> = ({ children, initialFilter }) => {
  const [filter, setFilter] = useState<StatisticFilter>(
    initialFilter || {
      fromDate: null,
      toDate: null,
      topicId: null,
      topicName: null,
    }
  );

  return (
    <FilterContext.Provider value={{ filter, setFilter }}>
      {children}
    </FilterContext.Provider>
  );
};

export const useFilterContext = () => {
  const context = useContext(FilterContext);

  if (!context) {
    throw new Error('useFilterContext must be used within a FilterProvider');
  }
  return context;
};
