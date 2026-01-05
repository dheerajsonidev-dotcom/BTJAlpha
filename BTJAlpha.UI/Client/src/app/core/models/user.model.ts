import { PagingRequestModel } from './PagingRequestModel.models';

export interface RegisterRequest {
  id?: string | null;
  fullName: string;
  email?: string | null;
  emailConfirmed?: boolean;
  isActive?: boolean;
  password: string;
  phoneNumber: string;
}

export interface LoginRequest {
  userName: string;
  password: string;
}

export interface AuthResponse {
  token: string;
  expiration?: string;
  user: AuthUser;
}

export interface AuthUser {
  id: string;
  fullName: string;
  email: string;
  role: string;
  phoneNumber?: string;
  emailConfirmed: boolean;
  isActive: boolean;
}

export interface UserModel {
  id: string;
  name: string;
  email: string;
  phone?: string;
  role: string;
}

export interface UserFilterPagingRequest extends PagingRequestModel {}

export interface UserResponse {
  id: string;
  name: string;
  email: string;
  phoneNumber?: string;
  isActive: boolean;
}
