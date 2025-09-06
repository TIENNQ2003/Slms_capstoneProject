import axiosInstance from '../../configs/AxiosConfig';

export type ReportReceiverSetting = {
  email: string;
  dailyEnabled: boolean;
  dailyPolicy: string;
  weeklyEnabled: boolean;
  weeklyPolicy: string;
  crisisAlertEnabled: boolean;
  crisisVolumePercent: number;
  crisisReachPercent: number;
  preferredTopicId: string;
  fromDate: string;
  toDate: string;
};

export const saveEmailReportSetting = async (payload: {
  receivers: ReportReceiverSetting[];
}) => {
  const res = await axiosInstance.post('/Report/email-setting', payload);
  return res.data;
};
