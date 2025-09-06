import { useEffect, useRef } from 'react';
import { toPng } from 'html-to-image';

export const useChartCapture = (
  onCapture: (image: string) => void,
  delay: number = 30000
) => {
  const ref = useRef<HTMLDivElement>(null);

  useEffect(() => {
    if (!ref.current) {
      console.warn('Chart ref is null. Chart may not be rendered yet.');
      return;
    }

    const timeout = setTimeout(() => {
      toPng(ref.current!, { skipFonts: true })
        .then((img) => onCapture(img))
        .catch((err) => console.error('Capture chart failed:', err));
    }, delay);

    return () => clearTimeout(timeout);
  });

  return ref;
};
