import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

import {
  Comment,
  CreateCommentRequest
} from '../models/comment.model';

@Injectable({
  providedIn: 'root'
})
export class CommentService {

  private readonly apiUrl =
    `${environment.apiUrl}/tasks`;

  constructor(
    private http: HttpClient
  ) {}

  getTaskComments(
    taskId: number
  ): Observable<Comment[]> {

    return this.http.get<Comment[]>(
      `${this.apiUrl}/${taskId}/comments`
    );
  }

  addComment(
    taskId: number,
    request: CreateCommentRequest
  ): Observable<any> {

    return this.http.post(
      `${this.apiUrl}/${taskId}/comments`,
      request
    );
  }
}