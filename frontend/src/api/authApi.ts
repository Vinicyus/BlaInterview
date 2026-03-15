import type { LoginRequest, LoginResponse, RegisterRequest, User } from '../types';
import axiosClient from './axiosClient';

export const authApi = {
  register: (data: RegisterRequest) =>
    axiosClient.post<User>('/auth/register', data).then((r) => r.data),

  login: (data: LoginRequest) =>
    axiosClient.post<LoginResponse>('/auth/login', data).then((r) => r.data),

  me: () =>
    axiosClient.get<User>('/auth/me').then((r) => r.data),
};
