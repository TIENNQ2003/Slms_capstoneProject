export function isTokenExpired(token: string): boolean {
  try {
    const payload = JSON.parse(base64UrlDecode(token.split('.')[1]));

    const now = Date.now() / 1000;

    if (!payload.exp) return true;

    return payload.exp < now;
  } catch (error) {
    return true;
  }
}

function base64UrlDecode(str: string) {
  str = str.replace(/-/g, '+').replace(/_/g, '/');
  while (str.length % 4 !== 0) str += '=';
  return atob(str);
}
