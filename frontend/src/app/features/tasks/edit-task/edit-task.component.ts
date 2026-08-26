import { Component, OnInit } from '@angular/core';
import {
  FormBuilder,
  Validators
} from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';

import { TaskService } from '../../../core/services/task.service';
import { UserService } from '../../../core/services/user.service';
import { TeamService } from '../../../core/services/team.service';

import { Task, UpdateTaskRequest } from '../../../core/models/task.model';
import { User } from '../../../core/models/user.model';
import { Team } from '../../../core/models/team.model';

import { CommentService }
  from '../../../core/services/comment.service';

import { Comment }
  from '../../../core/models/comment.model';

@Component({
  selector: 'app-edit-task',
  templateUrl: './edit-task.component.html',
  styleUrls: ['./edit-task.component.scss']
})
export class EditTaskComponent implements OnInit {

  taskId!: number;

  users: User[] = [];
  teams: Team[] = [];
  
  comments: Comment[] = [];

commentText = '';

loadingComments = true;

addingComment = false;

  loading = true;
  saving = false;

  errorMessage = '';
  

  taskForm = this.fb.group({

    title: [
      '',
      [
        Validators.required,
        Validators.maxLength(200)
      ]
    ],

    description: [
      '',
      Validators.required
    ],

    status: [
      'To Do',
      Validators.required
    ],

    priority: [
      'Medium',
      Validators.required
    ],

    dueDate: [
      '',
      Validators.required
    ],

    assignedToId: [
      null as number | null,
      Validators.required
    ],

    teamId: [
      null as number | null,
      Validators.required
    ]

  });

  constructor(
  private fb: FormBuilder,
  private taskService: TaskService,
  private userService: UserService,
  private teamService: TeamService,
  private commentService: CommentService,
  private route: ActivatedRoute,
  private router: Router
) {}

  ngOnInit(): void {

    this.taskId = Number(
      this.route.snapshot.paramMap.get('id')
    );

    if (!this.taskId) {
      this.router.navigate(['/tasks']);
      return;
    }

    this.loadData();
this.loadComments();
  }

  loadData(): void {

    this.loading = true;

    this.taskService
      .getTask(this.taskId)
      .subscribe({

        next: task => {

          this.loadUsers(task);
          this.loadTeams(task);

        },

        error: error => {

          console.error(
            'Task loading error:',
            error
          );

          this.errorMessage =
            error?.error?.message ??
            'Unable to load task.';

          this.loading = false;
        }

      });
  }

  loadComments(): void {

  this.loadingComments = true;

  this.commentService
    .getTaskComments(this.taskId)
    .subscribe({

      next: comments => {

        this.comments = comments;

        this.loadingComments = false;

      },

      error: error => {

        console.error(
          'Comments loading error:',
          error
        );

        this.loadingComments = false;

      }

    });
}

addComment(): void {

  const content =
    this.commentText.trim();

  if (!content) {
    return;
  }

  this.addingComment = true;

  this.commentService
    .addComment(
      this.taskId,
      {
        taskItemId: this.taskId,
        content: content
      }
    )
    .subscribe({

      next: () => {

        this.commentText = '';

        this.addingComment = false;

        this.loadComments();

      },

      error: error => {

        console.error(
          'Add comment error:',
          error
        );

        this.addingComment = false;

      }

    });
}

  loadUsers(task: Task): void {

    this.userService
      .getUsers()
      .subscribe({

        next: users => {

          this.users = users;

          this.patchTask(task);

        },

        error: error => {

          console.error(
            'Users loading error:',
            error
          );

          this.errorMessage =
            'Unable to load users.';

          this.loading = false;
        }

      });
  }

  loadTeams(task: Task): void {

    this.teamService
      .getTeams()
      .subscribe({

        next: teams => {

          this.teams = teams;

          this.patchTask(task);

        },

        error: error => {

          console.error(
            'Teams loading error:',
            error
          );

          this.errorMessage =
            'Unable to load teams.';

          this.loading = false;
        }

      });
  }

  patchTask(task: Task): void {

    this.taskForm.patchValue({

      title: task.title,

      description:
        task.description,

      status:
        task.status,

      priority:
        task.priority,

      dueDate:
        task.dueDate
          ? task.dueDate.substring(0, 10)
          : '',

      assignedToId:
        task.assignedToId,

      teamId:
        task.teamId

    });

    this.loading = false;
  }

  onSubmit(): void {

    if (this.taskForm.invalid) {

      this.taskForm.markAllAsTouched();

      return;
    }

    this.saving = true;

    this.errorMessage = '';

    const value =
      this.taskForm.getRawValue();

    const request: UpdateTaskRequest = {

      title: value.title!,

      description:
        value.description!,

      status:
        value.status!,

      priority:
        value.priority!,

      dueDate:
        value.dueDate!,

      assignedToId:
        value.assignedToId!,

      teamId:
        value.teamId!

    };

    this.taskService
      .updateTask(
        this.taskId,
        request
      )
      .subscribe({

        next: () => {

          this.saving = false;

          this.router.navigate([
            '/tasks'
          ]);

        },

        error: error => {

          console.error(
            'Update task error:',
            error
          );

          this.saving = false;

          this.errorMessage =
            error?.error?.message ??
            'Unable to update task.';
        }

      });
  }

  cancel(): void {

    this.router.navigate([
      '/tasks'
    ]);

  }
}