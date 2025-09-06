import { useState } from 'react';
import { SignUpForm } from './SignUpForm';
import { OtpVerificationForm } from './Otp/OtpVerificationForm';

export const SignUpPage = () => {
  const [isOtpStep, setIsOtpStep] = useState(false); // true khi đã gửi OTP
  const [userData, setUserData] = useState(null); // lưu email, password, fullname, ...

  return (
    <div style={{ maxWidth: 700, margin: 'auto', paddingTop: 60 }}>
      {!isOtpStep ? (
        <SignUpForm
          onOtpSent={(data) => {
            setUserData(data);
            setIsOtpStep(true); // chuyển sang bước nhập OTP
          }}
        />
      ) : (
        <OtpVerificationForm userData={userData} />
      )}
    </div>
  );
};
