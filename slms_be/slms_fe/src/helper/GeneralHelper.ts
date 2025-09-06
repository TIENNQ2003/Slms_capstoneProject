export const DEFAULT_PAGINATION = {
  current: 1,
  pageSize: 10,
};

export function getEmbedUrl(url: string): string {
  if (!url) return '';

  try {
    const lower = url.toLowerCase();

    // TikTok
    if (lower.includes('tiktok.com')) {
      const match = url.match(/\/video\/(\d+)/);
      if (match) {
        return `https://www.tiktok.com/embed/${match[1]}`;
      }
    }

    return ''; // fallback
  } catch {
    return '';
  }
}
