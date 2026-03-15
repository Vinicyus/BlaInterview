export interface User {
  id: string;
  username: string;
  email: string;
  createdAt: string;
}

export interface Task {
  id: string;
  title: string;
  description: string;
  status: TaskStatus;
  dueDate: string;
  userId: string;
  createdAt: string;
  updatedAt: string;
}

export type TaskStatus = 'Pending' | 'InProgress' | 'Completed' | 'Cancelled';

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  username: string;
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  user: User;
}

export interface CreateTaskRequest {
  title: string;
  description: string;
  status: TaskStatus;
  dueDate: string;
}

export type UpdateTaskRequest = CreateTaskRequest;
