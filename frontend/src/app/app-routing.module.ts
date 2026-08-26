import { NgModule } from '@angular/core';
import {
  RouterModule,
  Routes
} from '@angular/router';

import { LoginComponent }
  from './features/auth/login/login.component';

import { RegisterComponent }
  from './features/auth/register/register.component';

import { LayoutComponent }
  from './shared/layout/layout.component';

import { DashboardComponent }
  from './features/dashboard/dashboard.component';

  import { TasksComponent }
  from './features/tasks/tasks.component';

  import { CreateTaskComponent }
  from './features/tasks/create-task/create-task.component';

  import { EditTaskComponent }
  from './features/tasks/edit-task/edit-task.component';

  import { NotificationsComponent }
  from './features/notifications/notifications/notifications.component';

  import { TeamsComponent }
  from './features/teams/teams/teams.component';

  import { UsersComponent }
  from './features/users/users/users.component';

  import { RoleGuard }
  from './core/guards/role.guard';

const routes: Routes = [

  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full'
  },

  {
    path: 'login',
    component: LoginComponent
  },

  {
    path: 'register',
    component: RegisterComponent
  },

  {
    path: '',
    component: LayoutComponent,

    children: [

     {
  path: 'dashboard',
  component: DashboardComponent,
  canActivate: [RoleGuard],
  data: {
    roles: ['Admin', 'Manager', 'User']
  }
},

     {
  path: 'tasks',
  component: TasksComponent,
  canActivate: [RoleGuard],
  data: {
    roles: ['Admin', 'Manager', 'User']
  }
},

{
  path: 'tasks/create',
  component: CreateTaskComponent,
  canActivate: [RoleGuard],
  data: {
    roles: ['Admin', 'Manager']
  }
},

{
  path: 'tasks/edit/:id',
  component: EditTaskComponent,
  canActivate: [RoleGuard],
  data: {
    roles: ['Admin', 'Manager', 'User']
  }
},

{
  path: 'notifications',
  component: NotificationsComponent,
  canActivate: [RoleGuard],
  data: {
    roles: ['Admin', 'Manager', 'User']
  }
},

{
  path: 'teams',
  component: TeamsComponent,
  canActivate: [RoleGuard],
  data: {
    roles: ['Admin', 'Manager']
  }
},

{
  path: 'users',
  component: UsersComponent,
  canActivate: [RoleGuard],
  data: {
    roles: ['Admin']
  }
}

    ]
  }

];

@NgModule({
  imports: [
    RouterModule.forRoot(routes)
  ],

  exports: [
    RouterModule
  ]
})
export class AppRoutingModule {}