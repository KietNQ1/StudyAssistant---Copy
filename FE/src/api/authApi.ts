import httpClient from "./httpClient";

// Auth DTOs matching Backend
export interface LoginDto {
  email: string;
  password: string;
  deviceFingerprint?: string;
}

export interface RegisterDto {
  email: string;
  password: string;
  confirmPassword: string;
  fullName?: string;
}

export interface ChangePasswordDto {
  currentPassword: string;
  newPassword: string;
  confirmNewPassword: string;
}

export interface RefreshTokenDto {
  refreshToken: string;
  deviceFingerprint?: string;
}

export interface RevokeTokenDto {
  refreshToken: string;
}

export interface UserInfoDto {
  id: number;
  email: string;
  fullName?: string;
  role?: string;
  avatarUrl?: string;
}

export interface AuthResponseDto {
  accessToken: string;
  refreshToken: string;
  expiresAt: string;
  user: UserInfoDto;
}

export interface ApiResponse<T> {
  success: boolean;
  message?: string;
  data?: T;
}

const authApi = {
  /**
   * Register a new user
   * POST /api/auth/register
   */
  register: async (data: RegisterDto): Promise<ApiResponse<AuthResponseDto>> => {
    const response = await httpClient.post<ApiResponse<AuthResponseDto>>(
      "/auth/register",
      data
    );
    return response.data;
  },

  /**
   * Login with email and password
   * POST /api/auth/login
   */
  login: async (data: LoginDto): Promise<ApiResponse<AuthResponseDto>> => {
    const response = await httpClient.post<ApiResponse<AuthResponseDto>>(
      "/auth/login",
      data
    );
    return response.data;
  },

  /**
   * Refresh access token
   * POST /api/auth/refresh
   */
  refreshToken: async (
    data: RefreshTokenDto
  ): Promise<ApiResponse<AuthResponseDto>> => {
    const response = await httpClient.post<ApiResponse<AuthResponseDto>>(
      "/auth/refresh",
      data
    );
    return response.data;
  },

  /**
   * Revoke a specific refresh token
   * POST /api/auth/revoke
   * Requires: Authorization header
   */
  revokeToken: async (data: RevokeTokenDto): Promise<ApiResponse<void>> => {
    const response = await httpClient.post<ApiResponse<void>>(
      "/auth/revoke",
      data
    );
    return response.data;
  },

  /**
   * Logout - revoke all user tokens
   * POST /api/auth/logout
   * Requires: Authorization header
   */
  logout: async (): Promise<ApiResponse<void>> => {
    const response = await httpClient.post<ApiResponse<void>>("/auth/logout");
    return response.data;
  },

  /**
   * Change user password
   * POST /api/auth/change-password
   * Requires: Authorization header
   */
  changePassword: async (
    data: ChangePasswordDto
  ): Promise<ApiResponse<void>> => {
    const response = await httpClient.post<ApiResponse<void>>(
      "/auth/change-password",
      data
    );
    return response.data;
  },

  /**
   * Get current user profile
   * GET /api/auth/me
   * Requires: Authorization header
   */
  getCurrentUser: async (): Promise<
    ApiResponse<{
      id: number;
      email: string;
      fullName: string;
      role: string;
    }>
  > => {
    const response = await httpClient.get<
      ApiResponse<{
        id: number;
        email: string;
        fullName: string;
        role: string;
      }>
    >("/auth/me");
    return response.data;
  },

  /**
   * Validate access token
   * POST /api/auth/validate
   */
  validateToken: async (
    token: string
  ): Promise<ApiResponse<{ isValid: boolean }>> => {
    const response = await httpClient.post<
      ApiResponse<{ isValid: boolean }>
    >("/auth/validate", JSON.stringify(token), {
      headers: {
        "Content-Type": "application/json",
      },
    });
    return response.data;
  },
};

export default authApi;

