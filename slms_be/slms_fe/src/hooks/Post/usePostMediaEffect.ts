import { useEffect } from 'react';
import { IApiKeyStatusNotification, IReceiveNotification } from '../../types/crawler/interface/crawler.interface';
import signalRService from '../../services/signalrService';

type MediaEffectStatusHandler = (notification: IApiKeyStatusNotification) => void;

export const usePostByMediaEffect = (handler: MediaEffectStatusHandler) => {
    useEffect(() => {
        console.log('🎣 [usePostByMediaEffect] Hook mounted');

        const callback = (message: IReceiveNotification | string) => {
            console.log('🔔 [usePostByMediaEffect] Raw message received:', message);

            try {
                const parsed = typeof message === 'string' ? JSON.parse(message) : message;
                console.log('📝 [usePostByMediaEffect] Parsed message:', parsed);

                const messageCode = parsed.messageCode || parsed.Type;
                console.log('🏷️ [usePostByMediaEffect] Message code:', messageCode);

                // Thay đổi messageCode để phù hợp với MediaEffect
                // Bạn có thể cần thay đổi này dựa trên backend của bạn
                if (messageCode !== 'MediaEffectStatusUpdate' && messageCode !== 'ApiKeyStatusUpdate') {
                    console.log('🔕 [usePostByMediaEffect] Ignored messageCode:', messageCode);
                    return;
                }

                console.log('✅ [usePostByMediaEffect] Processing MediaEffect message');

                // Debug parsed data structure
                console.log('🔍 [usePostByMediaEffect] Parsed data structure:', {
                    statusCode: parsed.statusCode,
                    message: parsed.message,
                    requestId: parsed.requestId,
                    status: parsed.status,
                    data: parsed.data
                });

                // Improved data extraction based on your backend structure
                const normalized: IApiKeyStatusNotification = {
                    statusCode: parsed.statusCode || parsed.StatusCode || 200,
                    message: parsed.message || parsed.Message || 'MediaEffect status updated',
                    messageCode,
                    requestId: parsed.requestId || parsed.RequestId || parsed.data?.requestId,
                    status: parsed.status || parsed.Status ||
                        (parsed.statusCode === 200 ? 'completed' : 'error'),
                    data: {
                        // Dùng requestId thay vì apiKeyId cho MediaEffect
                        requestId: parsed.data?.requestId ||
                            parsed.data?.RequestId ||
                            parsed.requestId ||
                            parsed.RequestId,
                        apiKeyId: parsed.data?.apiKeyId ||
                            parsed.data?.ApiKeyId ||
                            parsed.apiKeyId ||
                            parsed.ApiKeyId
                    },
                };

                console.log('📤 [usePostByMediaEffect] Normalized data:', normalized);
                console.log('📤 [usePostByMediaEffect] Calling handler...');

                handler(normalized);

                console.log('✅ [usePostByMediaEffect] Handler called successfully');
            } catch (err) {
                console.error('❌ [usePostByMediaEffect] Failed to handle message:', err);
                console.error('❌ [usePostByMediaEffect] Original message:', message);
            }
        };

        console.log('📞 [usePostByMediaEffect] Subscribing to ReceiveNotification...');
        const unsubscribe = signalRService.subscribe('ReceiveNotification', callback);

        return () => {
            console.log('🔌 [usePostByMediaEffect] Unsubscribing...');
            unsubscribe();
        };
    }, [handler]);
};