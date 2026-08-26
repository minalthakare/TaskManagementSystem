export interface Comment {
  id: number;
  taskItemId: number;
  userId: number;
  userName: string;
  content: string;
  createdAt: string;
}

export interface CreateCommentRequest {
  taskItemId: number;
  content: string;
}