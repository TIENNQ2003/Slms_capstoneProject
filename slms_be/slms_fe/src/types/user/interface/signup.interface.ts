import { AuthProvider } from '../enum/user.enum';

export interface SignUpFormData {
  fullname: string;
  phone: string;
  email: string;
  address: string;
  password: string;
  confirmPassword: string;
  agreement: boolean;
  provider: AuthProvider.Local;
  imageUrl: File;
}

export interface SignUpGoogle {
  email: string;
  Id: string;
  fullname: string;
  given_name: string;
  family_name: string;
  imageUrl: string;
  locale: string;
  phone: string;
  address: string;
  provider: AuthProvider;
}

export interface GoogleExtraInfo {
  fullname: string;
  phone: string;
  address: string;
  password: string;
}

export interface GoogleData {
  email: string;
  Id: string;
  name: string;
  given_name: string;
  family_name: string;
  picture: string;
  locale: string;
}

export interface GoogleExtraInfoModalProps {
  open: boolean;
  onCancel: () => void;
  onSubmit: (values: GoogleExtraInfo) => void;
  loading: boolean;
}

export interface SignUpFormProps {
  onOtpSent: (values: SignUpFormData | (GoogleData & GoogleExtraInfo)) => void;
}

export interface ApiResponse {
  statusCode: string;
  message: string;
}
