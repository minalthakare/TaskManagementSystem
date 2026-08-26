export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
  role: string;
}

export interface LoginResponse {
  token: string;
  expiresAt: string;
  userId: number;
  firstName: string;
  lastName: string;
  email: string;
  role: string;
}