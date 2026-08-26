import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

import {
  Task,
  CreateTaskRequest,
  UpdateTaskRequest
} from '../models/task.model';

@Injectable({
  providedIn: 'root'
})
export class TaskService {

  private readonly apiUrl =
    `${environment.apiUrl}/Tasks`;

  constructor(
    private http: HttpClient
  ) {}

  getTasks(): Observable<Task[]> {
    return this.http.get<Task[]>(
      this.apiUrl
    );
  }

  getTask(id: number): Observable<Task> {
    return this.http.get<Task>(
      `${this.apiUrl}/${id}`
    );
  }

  createTask(
    request: CreateTaskRequest
  ): Observable<any> {
    return this.http.post(
      this.apiUrl,
      request
    );
  }

  updateTask(
    id: number,
    request: UpdateTaskRequest
  ): Observable<any> {
    return this.http.put(
      `${this.apiUrl}/${id}`,
      request
    );
  }

  deleteTask(id: number): Observable<any> {
    return this.http.delete(
      `${this.apiUrl}/${id}`
    );
  }
}