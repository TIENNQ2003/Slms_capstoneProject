import axiosInstance from '../../../configs/AxiosConfig';
import { LoginPayLoad } from '../models';

const AuthApis = {
  login: (data: LoginPayLoad): Promise<string> =>
    axiosInstance.post('/auth/login', data),
};

export default AuthApis;
