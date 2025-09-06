export const extractPublicId = (url: string): string | null => {
  try {
    const regex = /\/upload\/(?:v\d+\/)?(.+?)\.(jpg|png|jpeg|gif|webp)/;
    const match = url.match(regex);
    return match ? match[1] : null;
  } catch {
    return null;
  }
};

import { jwtDecode } from 'jwt-decode';

interface JwtPayload {
  exp: number;
  [key: string]: any;
}

export const isTokenValid = (token: string | null): boolean => {
  if (!token) return false;

  try {
    const decoded = jwtDecode<JwtPayload>(token);

    return decoded.exp * 1000 > Date.now();
  } catch (err) {
    console.error('Lỗi decode token:', err);
    return false;
  }
};
