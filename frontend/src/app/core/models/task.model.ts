export interface Task {
  id: number;
  title: string;
  description: string;
  status: string;
  priority: string;
  dueDate: string;
  assignedToId: number;
  assignedToName: string;
  teamId: number;
  teamName: string;
  createdById: number;
  createdByName: string;
  createdAt: string;
}

export interface CreateTaskRequest {
  title: string;
  description: string;
  priority: string;
  dueDate: string;
  assignedToId: number;
  teamId: number;
}

export interface UpdateTaskRequest {
  title: string;
  description: string;
  priority: string;
  dueDate: string;
  assignedToId: number;
  teamId: number;
  status: string;
}