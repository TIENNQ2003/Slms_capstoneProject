import * as signalR from '@microsoft/signalr';

const SIGNALR_URL = `${import.meta.env.VITE_API_SECRET}/notificationHub`;

type SubscriberCallback = (data: any) => void;

type Subscribers = {
  [eventName: string]: SubscriberCallback[];
};

class SignalRService {
  private connection: signalR.HubConnection | null = null;
  private subscribers: Subscribers = {};
  private isExplicitlyDisconnected: boolean = false;
  private isStarting: boolean = false;

  constructor() {
    this.startConnection();
  }

  async startConnection() {
    if (
      this.connection?.state === signalR.HubConnectionState.Connected ||
      this.connection?.state === signalR.HubConnectionState.Connecting ||
      this.connection?.state === signalR.HubConnectionState.Reconnecting ||
      this.isExplicitlyDisconnected ||
      this.isStarting
    ) {
      return;
    }
    this.isStarting = true;

    if (!this.connection) {
      this.connection = new signalR.HubConnectionBuilder()
        .withUrl(SIGNALR_URL, {
          skipNegotiation: true,
          transport: signalR.HttpTransportType.WebSockets,
        })
        .withAutomaticReconnect({
          nextRetryDelayInMilliseconds: (retryContext: {
            elapsedMilliseconds: number;
          }) => {
            return Math.min(retryContext.elapsedMilliseconds * 2, 10000);
          },
        })
        .configureLogging(signalR.LogLevel.Information)
        .build();
      this.setupConnectionEvents();
    }

    try {
      await this.connection.start();
      console.log('SignalR Connected. State:', this.connection.state);
      this.notifySubscribers('ConnectionStateChanged', true);
    } catch (err) {
      console.error('SignalR Connection Error:', err);
      setTimeout(() => this.startConnection(), 5000);
    } finally {
      this.isStarting = false;
    }
  }

  setupConnectionEvents() {
    this.connection?.on('SystemBalanceUpdated', (data: any) => {
      this.notifySubscribers('SystemBalanceUpdated', data);
    });

    this.connection?.onclose(() => {
      if (!this.isExplicitlyDisconnected) {
        console.log('Connection lost. Reconnecting...');
        if (
          this.connection?.state === signalR.HubConnectionState.Disconnected
        ) {
          this.startConnection();
        }
      }
    });
    this.connection?.on('ReceiveNotification', (message: any) => {
      console.log('[SignalR] Raw event ReceiveNotification:', message);

      try {
        const parsed = typeof message === 'string' ? JSON.parse(message) : message;
        
        this.notifySubscribers('ReceiveNotification', parsed);
      } catch (error) {
        console.error('[SignalR] Failed to parse message:', error);
      }
    });

    // this.connection?.on('ReceiveNotification', (message: any) => {
    //   console.log('[SignalR] Raw event ReceiveNotification:', message);
    //   this.notifySubscribers('ReceiveNotification', message);

    //   // if (message?.messageCode === 'CrawlingStatus') {
    //   //   this.notifySubscribers('CrawlingNotification', message);
    //   // }
    // });

    // Crawler-specific notifications
    this.connection?.on('CrawlingNotification', (message: any) => {
      console.log('[SignalR] Raw event CrawlingNotification:', message);
      this.notifySubscribers('CrawlingNotification', message);
    });

    // this.connection?.on('CrawlingLogNotification', (message: any) => {
    //   this.notifySubscribers('CrawlingLogNotification', message);
    // });
  }

  async sendNotificationToUser(userId: string, message: string) {
    if (
      !this.connection ||
      this.connection.state !== signalR.HubConnectionState.Connected
    ) {
      await this.startConnection();
    }
    try {
      return await this.connection!.invoke(
        'SendNotificationToUser',
        userId,
        message
      );
    } catch (error) {
      console.error('Invoke SendNotificationToUser failed:', error);
      throw error;
    }
  }

  async sendCrawlingTopicMessag(message: string) {
    if (
      !this.connection ||
      this.connection.state !== signalR.HubConnectionState.Connected
    ) {
      await this.startConnection();
    }
    // eslint-disable-next-line no-useless-catch
    try {
      return await this.connection!.invoke('sendCrawlingTopicMessage', message);
    } catch (error) {
      throw error;
    }
  }

  async sendNotificationToAll(message: string) {
    if (
      !this.connection ||
      this.connection.state !== signalR.HubConnectionState.Connected
    ) {
      await this.startConnection();
    }
    try {
      return await this.connection!.invoke('SendNotificationToAll', message);
    } catch (error) {
      console.error('Invoke SendNotificationToAll failed:', error);
      throw error;
    }
  }

  subscribe(eventName: string, callback: SubscriberCallback) {
    if (!this.subscribers[eventName]) {
      this.subscribers[eventName] = [];
    }
    this.subscribers[eventName].push(callback);
    return () => this.unsubscribe(eventName, callback);
  }

  unsubscribe(eventName: string, callback: SubscriberCallback) {
    if (this.subscribers[eventName]) {
      this.subscribers[eventName] = this.subscribers[eventName].filter(
        (cb) => cb !== callback
      );
    }
  }

  notifySubscribers(eventName: string, data: any) {
    if (this.subscribers[eventName]) {
      this.subscribers[eventName].forEach((callback) => callback(data));
    }
  }

  async stopConnection() {
    if (this.connection) {
      await this.connection.stop();
      this.connection = null;
    }
  }

  // Getter for connection state
}

const signalRService = new SignalRService();
export default signalRService;