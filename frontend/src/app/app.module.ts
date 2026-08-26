import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';

import { HttpClientModule } from '@angular/common/http';
import {
  FormsModule,
  ReactiveFormsModule
} from '@angular/forms';

import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';

import { LoginComponent } from './features/auth/login/login.component';
import { RegisterComponent } from './features/auth/register/register.component';
import { DashboardComponent } from './features/dashboard/dashboard.component';

import { HTTP_INTERCEPTORS } from '@angular/common/http';
import { AuthInterceptor } from './core/interceptors/auth.interceptor';
import { LayoutComponent } from './shared/layout/layout.component';

import { MatToolbarModule } from '@angular/material/toolbar';
import { RouterModule } from '@angular/router';

import { TasksComponent }
  from './features/tasks/tasks.component';

  import { MatSelectModule } from '@angular/material/select';

  import { CreateTaskComponent }
  from './features/tasks/create-task/create-task.component';
import { EditTaskComponent } from './features/tasks/edit-task/edit-task.component';
import { NotificationsComponent }
  from './features/notifications/notifications/notifications.component';
import { TeamsComponent } from './features/teams/teams/teams.component';
import { UsersComponent } from './features/users/users/users.component';



@NgModule({
 declarations: [
  AppComponent,
  LoginComponent,
  RegisterComponent,
  DashboardComponent,
  LayoutComponent,
  TasksComponent,
  CreateTaskComponent,
  EditTaskComponent,
  NotificationsComponent,
  TeamsComponent,
  UsersComponent
],

  imports: [
    BrowserModule,
    BrowserAnimationsModule,

    AppRoutingModule,
    FormsModule,

    HttpClientModule,
    ReactiveFormsModule,

    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatToolbarModule,
    MatSelectModule,
  ],

  providers: [
  {
    provide: HTTP_INTERCEPTORS,
    useClass: AuthInterceptor,
    multi: true
  }
],

  bootstrap: [
    AppComponent
  ]
})
export class AppModule {}