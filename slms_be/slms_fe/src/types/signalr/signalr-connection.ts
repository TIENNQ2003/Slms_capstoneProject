export class SignalRConnection {
  private callbacks: { [method: string]: Function[] } = {};
  private isConnected = false;

  constructor(private url: string) {}

  async start() {
    // Simulate connection setup
    console.log('SignalR connecting to:', this.url);
    this.isConnected = true;
    return Promise.resolve();
  }

  on(method: string, callback: Function) {
    if (!this.callbacks[method]) {
      this.callbacks[method] = [];
    }
    this.callbacks[method].push(callback);
  }

  off(method: string, callback?: Function) {
    if (!this.callbacks[method]) return;
    if (callback) {
      this.callbacks[method] = this.callbacks[method].filter(
        (cb) => cb !== callback
      );
    } else {
      this.callbacks[method] = [];
    }
  }

  // Simulate receiving SignalR message
  simulateMessage(method: string, data: any) {
    if (this.callbacks[method]) {
      this.callbacks[method].forEach((callback) => callback(data));
    }
  }

  async stop() {
    this.isConnected = false;
  }

  get connectionState() {
    return this.isConnected ? 'Connected' : 'Disconnected';
  }
}
