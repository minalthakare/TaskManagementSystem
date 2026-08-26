import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

import { Notification }
  from '../models/notification.model';

@Injectable({
  providedIn: 'root'
})
export class NotificationService {

  private readonly apiUrl =
    `${environment.apiUrl}/Notifications`;

  constructor(
    private http: HttpClient
  ) {}

  getNotifications(): Observable<Notification[]> {

    return this.http.get<Notification[]>(
      this.apiUrl
    );
  }

  getUnreadNotifications(): Observable<Notification[]> {

    return this.http.get<Notification[]>(
      `${this.apiUrl}/unread`
    );
  }

  markAsRead(
    id: number
  ): Observable<any> {

    return this.http.patch(
      `${this.apiUrl}/${id}/read`,
      {}
    );
  }
}