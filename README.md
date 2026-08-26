# Task Management System

A role-based full-stack Task Management System that allows organizations to manage users, teams, tasks, task progress, comments, and notifications.

The application provides different capabilities for Admin, Manager, and User roles with secure JWT authentication and role-based authorization.

---

## Project Overview

The Task Management System is a full-stack web application designed to help organizations manage teams and tasks efficiently.

The system supports:

- User registration and login
- Role-based access control
- Team management
- Task creation and assignment
- Task status tracking
- Task priorities and deadlines
- Task comments
- In-app notifications
- Dashboard and task summaries
- Automated backend testing
- GitHub Actions CI

---

# Features

## Authentication & Authorization

- User registration
- User login
- JWT-based authentication
- BCrypt password hashing
- Role-based authorization
- Protected API endpoints
- Angular route guards
- Role-based navigation
- Role-based UI controls
- Token-based API authentication
- Token expiration handling

---

## User Management

Administrators can manage application users.

Features include:

- View users
- User roles
- Active/inactive user status
- User authentication
- User profile information

---

## Team Management

Teams allow organizations to group users and manage their work.

Features include:

- Create teams
- View teams
- Assign managers to teams
- Assign users to teams
- View team members
- Role-based team access

Team management is available to Admins and Managers according to their permissions.

---

## Task Management

The system provides complete task management functionality.

Features include:

- Create tasks
- Assign tasks to users
- Assign tasks to team members
- Edit tasks
- View tasks
- Track task status
- Set task priority
- Set task due date
- Role-based task access

---

## Task Statuses

Tasks support three statuses:

```text
To Do
In Progress
Done