import {
  Component,
  OnInit
} from '@angular/core';

import { NotificationService }
  from '../../../core/services/notification.service';

import { Notification }
  from '../../../core/models/notification.model';

@Component({
  selector: 'app-notifications',
  templateUrl: './notifications.component.html',
  styleUrls: ['./notifications.component.scss']
})
export class NotificationsComponent implements OnInit {

  notifications: Notification[] = [];

  loading = true;

  errorMessage = '';

  constructor(
    private notificationService: NotificationService
  ) {}

  ngOnInit(): void {
    this.loadNotifications();
  }

  loadNotifications(): void {

    this.loading = true;

    this.notificationService
      .getNotifications()
      .subscribe({

        next: (notifications: Notification[]) => {

          this.notifications = notifications;

          this.loading = false;
        },

        error: (error: any) => {

          console.error(
            'Notifications error:',
            error
          );

          this.errorMessage =
            'Unable to load notifications.';

          this.loading = false;
        }

      });
  }

  markAsRead(
    notification: Notification
  ): void {

    if (notification.isRead) {
      return;
    }

    this.notificationService
      .markAsRead(notification.id)
      .subscribe({

        next: () => {

          notification.isRead = true;

        },

        error: (error: any) => {

          console.error(
            'Mark notification as read error:',
            error
          );

        }

      });
  }
}