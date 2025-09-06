import { useEffect, useRef } from 'react';
import backgroundVideo from '../../assets/sign_in_background.mp4';

export const VideoBackground = () => {
  const videoRef = useRef<HTMLVideoElement>(null);

  useEffect(() => {
    const video = videoRef.current;
    if (!video) return;

    const handleLoadedData = () => {
      let attempts = 0;
      const maxAttempts = 3;

      const tryPlay = () => {
        video
          .play()
          .then(() => console.log('Video played successfully'))
          .catch((error) => {
            attempts++;
            if (attempts < maxAttempts) {
              setTimeout(tryPlay, 200);
            } else {
              console.error('Video autoplay failed after retries:', error);
            }
          });
      };

      tryPlay();
    };

    video.addEventListener('loadeddata', handleLoadedData);
    return () => {
      video.removeEventListener('loadeddata', handleLoadedData);
    };
  }, []);

  return (
    <video
      ref={videoRef}
      autoPlay
      loop
      muted
      playsInline
      preload="auto"
      style={{
        position: 'fixed',
        top: 0,
        left: 0,
        width: '100%',
        height: '100%',
        objectFit: 'cover',
        zIndex: 0,
      }}
    >
      <source src={backgroundVideo} type="video/mp4" />
    </video>
  );
};
