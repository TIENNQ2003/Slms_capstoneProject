import { useEffect } from 'react';
import { IApiKeyStatusNotification, IReceiveNotification } from '../../types/crawler/interface/crawler.interface';
import signalRService from '../../services/signalrService';

type ApiKeyStatusHandler = (notification: IApiKeyStatusNotification) => void;

export const useApiKeyStatus = (handler: ApiKeyStatusHandler) => {
    useEffect(() => {
        const callback = (message: IReceiveNotification | string) => {
            console.log('useApiKeyStatus] Raw message received:', message);
            try {
                const parsed = typeof message === 'string' ? JSON.parse(message) : message;

                const messageCode = parsed.messageCode || parsed.Type;

                if (messageCode !== 'ApiKeyStatusUpdate') {
                    return;
                }
                // Improved data extraction based on your backend structure
                const normalized: IApiKeyStatusNotification = {
                    statusCode: parsed.statusCode || parsed.StatusCode || 200,
                    message: parsed.message || parsed.Message || 'Status updated',
                    messageCode,
                    requestId: parsed.requestId || parsed.RequestId || parsed.data?.requestId,
                    // Backend gửi "completed" trong backend log nhưng frontend nhận undefined
                    // Có thể backend structure khác, thử fallback
                    status: parsed.status || parsed.Status ||
                        (parsed.statusCode === 200 ? 'completed' : 'error'),
                    data: {
                        // Backend log shows apiKeyId nhưng frontend nhận undefined
                        // Thử các field name khác nhau
                        ApiKeyId: parsed.data?.apiKeyId ||
                            parsed.data?.ApiKeyId ||
                            parsed.apiKeyId ||
                            parsed.ApiKeyId,
                        requestId: parsed.data?.requestId ||
                            parsed.data?.RequestId ||
                            parsed.requestId ||
                            parsed.RequestId
                    },
                };

                handler(normalized);
            } catch (err) {
                console.error('❌ [useApiKeyStatus] Original message:', message);
            }
        };

        const unsubscribe = signalRService.subscribe('ReceiveNotification', callback);

        return () => {
            unsubscribe();
        };
    }, [handler]);
};