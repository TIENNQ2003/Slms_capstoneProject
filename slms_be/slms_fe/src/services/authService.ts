import { jwtDecode } from 'jwt-decode';

export function decodeJwt(token: string): any {
  if (!token) return null;
  try {
    return jwtDecode(token);
  } catch (e) {
    return null;
  }
}

export function getCurrentUserId(): string | null {
  const token = localStorage.getItem('accessToken');
  if (!token) return null;
  try {
    const payload = jwtDecode(token) as any;
    return payload.userId || payload.Id || null;
  } catch {
    return null;
  }
}
