import type { CreateTaskRequest, Task, UpdateTaskRequest } from '../types';
import axiosClient from './axiosClient';

export const tasksApi = {
  getAll: () =>
    axiosClient.get<Task[]>('/tasks').then((r) => r.data),

  getById: (id: string) =>
    axiosClient.get<Task>(`/tasks/${id}`).then((r) => r.data),

  create: (data: CreateTaskRequest) =>
    axiosClient.post<Task>('/tasks', data).then((r) => r.data),

  update: (id: string, data: UpdateTaskRequest) =>
    axiosClient.put<Task>(`/tasks/${id}`, data).then((r) => r.data),

  delete: (id: string) =>
    axiosClient.delete(`/tasks/${id}`),
};
