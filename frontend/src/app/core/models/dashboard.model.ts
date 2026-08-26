export interface DashboardStatusCount {
  status: string;
  count: number;
}

export interface DashboardUserStatus {
  userId: number;
  userName: string;
  toDo: number;
  inProgress: number;
  done: number;
  total: number;
}

export interface DashboardPriorityCount {
  priority: string;
  count: number;
}

export interface Dashboard {
  totalTasks: number;
  toDo: number;
  inProgress: number;
  done: number;
  overdueTasks: number;
  upcomingTasks: number;
  statusSummary: DashboardStatusCount[];
  userStatusSummary: DashboardUserStatus[];
  prioritySummary: DashboardPriorityCount[];
}