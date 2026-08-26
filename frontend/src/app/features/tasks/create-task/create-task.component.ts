import { Component, OnInit } from '@angular/core';
import {
  FormBuilder,
  Validators
} from '@angular/forms';

import { Router } from '@angular/router';

import { TaskService }
  from '../../../core/services/task.service';

import { UserService }
  from '../../../core/services/user.service';

import { User }
  from '../../../core/models/user.model';

 import { TeamService }
  from '../../../core/services/team.service';

import { Team }
  from '../../../core/models/team.model';

@Component({
  selector: 'app-create-task',
  templateUrl: './create-task.component.html',
  styleUrls: ['./create-task.component.scss']
})
export class CreateTaskComponent implements OnInit {

  users: User[] = [];

 teams: Team[] = [];

  loading = false;

  loadingUsers = true;

  loadingTeams = true;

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
      [
        Validators.required
      ]
    ],

    priority: [
      'Medium',
      [
        Validators.required
      ]
    ],

    dueDate: [
      '',
      [
        Validators.required
      ]
    ],

    assignedToId: [
      null as number | null,
      [
        Validators.required
      ]
    ],

    teamId: [
      null as number | null,
      [
        Validators.required
      ]
    ]

  });

 constructor(
  private fb: FormBuilder,
  private taskService: TaskService,
  private userService: UserService,
  private teamService: TeamService,
  private router: Router
) {}

  ngOnInit(): void {
  this.loadUsers();
  this.loadTeams();
}

  loadUsers(): void {

    this.loadingUsers = true;

    this.userService
      .getUsers()
      .subscribe({

        next: users => {

          this.users = users;

          this.loadingUsers = false;
        },

        error: error => {

          console.error(
            'Users error:',
            error
          );

          this.errorMessage =
            'Unable to load users.';

          this.loadingUsers = false;
        }

      });
  }

  loadTeams(): void {

  this.loadingTeams = true;

  this.teamService
    .getTeams()
    .subscribe({

      next: teams => {

        this.teams = teams;

        this.loadingTeams = false;
      },

      error: error => {

        console.error(
          'Teams error:',
          error
        );

        this.errorMessage =
          'Unable to load teams.';

        this.loadingTeams = false;
      }

    });
}

  onSubmit(): void {

    if (this.taskForm.invalid) {

      this.taskForm.markAllAsTouched();

      return;
    }

    this.loading = true;

    this.errorMessage = '';

    const formValue =
      this.taskForm.getRawValue();

    const request = {

      title: formValue.title!,

      description:
        formValue.description!,

      priority:
        formValue.priority!,

      dueDate:
        formValue.dueDate!,

      assignedToId:
        formValue.assignedToId!,

      teamId:
        formValue.teamId!

    };

    this.taskService
      .createTask(request)
      .subscribe({

        next: () => {

          this.loading = false;

          this.router.navigate([
            '/tasks'
          ]);

        },

        error: error => {

          console.error(
            'Create task error:',
            error
          );

          this.loading = false;

          this.errorMessage =
            error?.error?.message ??
            'Unable to create task.';
        }

      });
  }

  cancel(): void {

    this.router.navigate([
      '/tasks'
    ]);

  }
}