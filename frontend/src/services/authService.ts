import api, { setCsrfToken } from "../api/axiosInstance";

import type {
  AuthResponse,
  LoginRequest,
  RegisterRequest,
  AuthUser,
} from "../models/auth";

interface CsrfResponse {
  csrfToken: string;
}

export const initializeCsrf = async (): Promise<void> => {
  const response = await api.get<CsrfResponse>("/auth/csrf");

  setCsrfToken(response.data.csrfToken);
};

export const authService = {
  async login(data: LoginRequest): Promise<AuthResponse> {
    // Get a CSRF token before sending the login request.
    await initializeCsrf();

    const response = await api.post<AuthResponse>("/auth/login", data);

    // The backend sets the JWT in an HttpOnly cookie.
    // Do not store or read the JWT in frontend code.
    return response.data;
  },

  async register(data: RegisterRequest): Promise<AuthResponse> {
    await initializeCsrf();

    const response = await api.post<AuthResponse>("/auth/register", data);

    return response.data;
  },

  async getCurrentUser(): Promise<AuthUser> {
    // Reinitialize after a page reload so future POST/PUT/DELETE
    // requests have a CSRF token available in memory.
    await initializeCsrf();

    const response = await api.get<AuthUser>("/auth/me");

    return response.data;
  },

  async logout(): Promise<void> {
    // Logout is a POST request, so it also requires CSRF protection.
    await initializeCsrf();

    await api.post("/auth/logout");

    setCsrfToken(null);
  },
};
