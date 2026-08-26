import { Component, OnInit } from '@angular/core';

import { TaskService }
  from '../../core/services/task.service';

import { Task }
  from '../../core/models/task.model';
import { AuthService } from 'src/app/core/services/auth.service';

  

@Component({
  selector: 'app-tasks',
  templateUrl: './tasks.component.html',
  styleUrls: ['./tasks.component.scss']
})
export class TasksComponent implements OnInit {

  tasks: Task[] = [];

  loading = true;

  errorMessage = '';

  constructor(
  private taskService: TaskService,
  private authService: AuthService
) {}

get role(): string | null {
  return this.authService.getRole();
}

get isAdmin(): boolean {
  return this.role === 'Admin';
}

get isManager(): boolean {
  return this.role === 'Manager';
}

  ngOnInit(): void {
    this.loadTasks();
  }

  loadTasks(): void {

    this.loading = true;

    this.taskService
      .getTasks()
      .subscribe({

        next: response => {

          this.tasks = response;

          this.loading = false;
        },

        error: error => {

          console.error(
            'Tasks error:',
            error
          );

          this.errorMessage =
            error?.error?.message ??
            'Unable to load tasks.';

          this.loading = false;
        }

      });
  }

  deleteTask(id: number): void {

    if (!confirm(
      'Are you sure you want to delete this task?'
    )) {
      return;
    }

    this.taskService
      .deleteTask(id)
      .subscribe({

        next: () => {
          this.loadTasks();
        },

        error: error => {

          this.errorMessage =
            error?.error?.message ??
            'Unable to delete task.';

        }

      });
  }
}