import { Component, OnInit } from '@angular/core';

import { UserService }
  from '../../../core/services/user.service';

import { User }
  from '../../../core/models/user.model';

@Component({
  selector: 'app-users',
  templateUrl: './users.component.html',
  styleUrls: ['./users.component.scss']
})
export class UsersComponent implements OnInit {

  users: User[] = [];

  loading = true;

  errorMessage = '';

  constructor(
    private userService: UserService
  ) {}

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(): void {

    this.loading = true;

    this.userService
      .getUsers()
      .subscribe({

        next: (users: User[]) => {
          this.users = users;
          this.loading = false;
        },

        error: (error: any) => {

          console.error(
            'Users loading error:',
            error
          );

          this.errorMessage =
            error?.error?.message ??
            'Unable to load users.';

          this.loading = false;
        }

      });
  }
}