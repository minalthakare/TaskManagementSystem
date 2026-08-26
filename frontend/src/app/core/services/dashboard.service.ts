import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

import { Dashboard } from '../models/dashboard.model';

@Injectable({
  providedIn: 'root'
})
export class DashboardService {

  private readonly apiUrl =
    `${environment.apiUrl}/Dashboard`;

  constructor(
    private http: HttpClient
  ) {}

  getDashboard(
    status: string = 'All',
    priority: string = 'All',
    deadline: string = 'All'
  ): Observable<Dashboard> {

    let params = new HttpParams();

    if (status !== 'All') {
      params = params.set('status', status);
    }

    if (priority !== 'All') {
      params = params.set('priority', priority);
    }

    if (deadline !== 'All') {
      params = params.set('deadline', deadline);
    }

    return this.http.get<Dashboard>(
      this.apiUrl,
      { params }
    );
  }
}