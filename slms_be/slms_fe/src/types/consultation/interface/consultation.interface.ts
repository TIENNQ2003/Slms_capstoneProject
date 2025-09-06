import { ConsultationStatus } from '../enum/consultation.enum';

export interface ICreateConsultation {
  fullName: string;
  phoneNumber: string;
  email: string;
  company: string;
  position: string;
  detailDemand: string;
}

export interface IConsultationItem {
  id: string;
  fullName: string;
  email: string;
  phoneNumber: string;
  content: string;
  createdDate: string;
  detailDemand: string;
}

export interface ISupportedFormItem {
  id: string;
  email: string;
  detailDemand: string;
  status: ConsultationStatus;
  createdDate: string;
}

export interface ISupportItemEdit {
  status: ConsultationStatus;
}
