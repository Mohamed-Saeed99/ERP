import { Injectable, NgZone } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import * as signalR from '@microsoft/signalr';
import { BehaviorSubject } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class NotificationsService {
  private apiUrl = 'https://erp-api.mogasoft.net/api/Notifications';
  private hubUrl = 'https://erp-api.mogasoft.net/hubs/notifications';

  private hubConnection!: signalR.HubConnection;
  private connectionStarted = false;

  notifications$ = new BehaviorSubject<any[]>([]);
  unreadCount$ = new BehaviorSubject<number>(0);

  private originalTitle = document.title;
  private titleInterval: any;
  private soundInterval: any;
  private sound = new Audio('assets/vendors/sounds/bell-notification.wav');

  constructor(private http: HttpClient, private ngZone: NgZone) {}

  async startConnection(): Promise<void> {
    if (
      this.connectionStarted &&
      this.hubConnection?.state === signalR.HubConnectionState.Connected
    ) {
      return;
    }

    const userId = sessionStorage.getItem('userId');
    if (!userId) {
      console.error('User ID not found');
      return;
    }

    console.log('🟡 Starting connection for user:', userId);

    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(`${this.hubUrl}?userId=${userId}`, {
        skipNegotiation: false,
        transport: signalR.HttpTransportType.WebSockets,
      })
      .withAutomaticReconnect([0, 2000, 5000, 10000, 30000])
      .configureLogging(signalR.LogLevel.Information)
      .build();

    this.setupHubListeners();

    try {
      await this.hubConnection.start();
      this.connectionStarted = true;

      this.ngZone.run(() => {
        console.log(
          'SignalR Connected - ConnectionId:',
          this.hubConnection.connectionId
        );
        this.joinUserGroup(userId);
        this.loadInitialData();
      });
    } catch (err) {
      this.ngZone.run(() => {
        console.error('Connection failed:', err);
        this.connectionStarted = false;
      });
    }
  }

  private async joinUserGroup(userId: string): Promise<void> {
    try {
      await this.hubConnection.invoke('JoinUserGroup', userId);
      console.log(`User ${userId} joined group successfully`);
    } catch (err) {
      console.error('Failed to join group:', err);
    }
  }

  private setupHubListeners(): void {
    this.hubConnection.on('ReceiveNotification', (notification) => {
      this.ngZone.run(() => {
        console.log('🔔 REAL-TIME: New notification received:', notification);
        this.handleNewNotification(notification);
      });
    });

    this.hubConnection.on('UnreadCountUpdated', (count: number) => {
      this.ngZone.run(() => {
        console.log(' REAL-TIME: Unread count updated:', count);
        this.unreadCount$.next(count);
      });
    });

    this.hubConnection.onclose((error) => {
      this.ngZone.run(() => {
        console.log('Connection closed');
        this.connectionStarted = false;
      });
    });

    this.hubConnection.onreconnected((connectionId) => {
      this.ngZone.run(() => {
        console.log(' Reconnected:', connectionId);
        this.connectionStarted = true;
        const userId = sessionStorage.getItem('userId');
        if (userId) this.joinUserGroup(userId);
      });
    });
  }

  private handleNewNotification(notification: any): void {
    const current = this.notifications$.value;
    this.notifications$.next([notification, ...current]);

    this.unreadCount$.next(this.unreadCount$.value + 1);

    this.playNotificationSound();
    if (document.hidden) {
      this.startTitleBlink();
    }
  }

  private playNotificationSound(): void {
    try {
      this.sound.currentTime = 0;
      this.sound.play().catch((e) => console.log('🔇 Sound play failed:', e));
    } catch (e) {
      console.log('🔇 Sound error:', e);
    }
  }

  private loadInitialData(): void {
    this.loadNotifications();
    this.loadUnreadCount();
  }

  loadNotifications(page = 1, pageSize = 10000): void {
    this.http
      .get<any>(`${this.apiUrl}?page=${page}&pageSize=${pageSize}`)
      .subscribe({
        next: (res) => {
          const notif = res?.result?.data || [];
          this.notifications$.next(notif);
        },
        error: (err) => console.error('Error loading notifications:', err),
      });
  }

  loadUnreadCount(): void {
    this.http.get<any>(`${this.apiUrl}/unread-count`).subscribe({
      next: (res) => {
        const count = res?.result ?? 0;
        this.unreadCount$.next(count);
      },
      error: (err) => console.error('Error loading unread count:', err),
    });
  }

  markAsRead(id: number): void {
    this.http.post(`${this.apiUrl}/mark-read/${id}`, {}).subscribe({
      next: () => {
        const updated = this.notifications$.value.map((n) =>
          n.id === id ? { ...n, isRead: true } : n
        );
        this.notifications$.next(updated);
      },
      error: (err) => console.error('Error marking as read:', err),
    });
  }

  markAllAsRead(): void {
    this.http.post(`${this.apiUrl}/mark-all-read`, {}).subscribe({
      next: () => {
        const updated = this.notifications$.value.map((n) => ({
          ...n,
          isRead: true,
        }));
        this.notifications$.next(updated);
        this.unreadCount$.next(0);
      },
      error: (err) => console.error('Error marking all as read:', err),
    });
  }

  private startTitleBlink(): void {
    if (this.titleInterval) return;
    let toggle = false;
    this.titleInterval = setInterval(() => {
      document.title = toggle ? 'New Notification!' : this.originalTitle;
      toggle = !toggle;
    }, 1000);

    document.addEventListener('visibilitychange', () => {
      if (!document.hidden) this.stopAlerts();
    });
  }

  private startSoundAlert(): void {
    if (this.soundInterval) return;
    this.sound.play().catch(() => {});
  }
  enableSound() {
    this.sound.play().catch(() => {});
  }

  private stopAlerts(): void {
    if (this.titleInterval) {
      clearInterval(this.titleInterval);
      this.titleInterval = null;
      document.title = this.originalTitle;
    }

    if (this.soundInterval) {
      clearInterval(this.soundInterval);
      this.soundInterval = null;
    }
  }
  stopConnection(): void {
    if (this.hubConnection) {
      this.hubConnection.stop().then(() => {
        console.log('SignalR connection stopped');
        this.connectionStarted = false;
      });
    }
  }
}
