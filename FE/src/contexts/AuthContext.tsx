import React, { createContext, useContext, useState, useEffect, ReactNode } from "react";
import authApi, { AuthResponseDto, LoginDto, RegisterDto, UserInfoDto } from "../api/authApi";
import { STORAGE_KEYS, AUTH_CONFIG } from "../config/constants";
import { getDeviceFingerprint } from "../utils/deviceFingerprint";
import { AuthError, isApiErrorResponse } from "../types/errors";

interface AuthContextType {
  user: UserInfoDto | null;
  accessToken: string | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  login: (data: LoginDto) => Promise<void>;
  register: (data: RegisterDto) => Promise<void>;
  logout: () => Promise<void>;
  refreshToken: () => Promise<void>;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

interface AuthProviderProps {
  children: ReactNode;
}

export const AuthProvider: React.FC<AuthProviderProps> = ({ children }) => {
  const [user, setUser] = useState<UserInfoDto | null>(null);
  const [accessToken, setAccessToken] = useState<string | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  // Load user from localStorage on mount
  useEffect(() => {
    const loadUser = async () => {
      try {
        const storedToken = localStorage.getItem(STORAGE_KEYS.ACCESS_TOKEN);
        const storedUser = localStorage.getItem(STORAGE_KEYS.USER);

        if (storedToken && storedUser) {
          setAccessToken(storedToken);
          setUser(JSON.parse(storedUser));
          
          // Verify token is still valid
          try {
            const response = await authApi.getCurrentUser();
            if (response.success && response.data) {
              setUser(response.data);
              localStorage.setItem(STORAGE_KEYS.USER, JSON.stringify(response.data));
            }
          } catch (error) {
            // Token might be expired, try to refresh
            await refreshToken();
          }
        }
      } catch (error) {
        console.error("Failed to load user:", error);
        clearAuthData();
      } finally {
        setIsLoading(false);
      }
    };

    loadUser();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, []);

  const saveAuthData = (authData: AuthResponseDto) => {
    localStorage.setItem(STORAGE_KEYS.ACCESS_TOKEN, authData.accessToken);
    localStorage.setItem(STORAGE_KEYS.REFRESH_TOKEN, authData.refreshToken);
    localStorage.setItem(STORAGE_KEYS.USER, JSON.stringify(authData.user));
    setAccessToken(authData.accessToken);
    setUser(authData.user);
  };

  const clearAuthData = () => {
    localStorage.removeItem(STORAGE_KEYS.ACCESS_TOKEN);
    localStorage.removeItem(STORAGE_KEYS.REFRESH_TOKEN);
    localStorage.removeItem(STORAGE_KEYS.USER);
    setAccessToken(null);
    setUser(null);
  };

  const login = async (data: LoginDto) => {
    try {
      // Add device fingerprint if enabled
      const loginData = {
        ...data,
        ...(AUTH_CONFIG.ENABLE_DEVICE_FINGERPRINT && {
          deviceFingerprint: getDeviceFingerprint(),
        }),
      };

      const response = await authApi.login(loginData);
      if (response.success && response.data) {
        saveAuthData(response.data);
      } else {
        throw new AuthError(response.message || "Login failed");
      }
    } catch (error) {
      console.error("Login error:", error);
      if (isApiErrorResponse(error)) {
        throw new AuthError(error.response.data.message);
      }
      throw error;
    }
  };

  const register = async (data: RegisterDto) => {
    try {
      const response = await authApi.register(data);
      if (response.success && response.data) {
        saveAuthData(response.data);
      } else {
        throw new AuthError(response.message || "Registration failed");
      }
    } catch (error) {
      console.error("Registration error:", error);
      if (isApiErrorResponse(error)) {
        throw new AuthError(error.response.data.message);
      }
      throw error;
    }
  };

  const logout = async () => {
    try {
      await authApi.logout();
    } catch (error) {
      console.error("Logout error:", error);
    } finally {
      clearAuthData();
    }
  };

  const refreshToken = async () => {
    try {
      const storedRefreshToken = localStorage.getItem(STORAGE_KEYS.REFRESH_TOKEN);
      if (!storedRefreshToken) {
        throw new AuthError("No refresh token available");
      }

      const refreshData = {
        refreshToken: storedRefreshToken,
        ...(AUTH_CONFIG.ENABLE_DEVICE_FINGERPRINT && {
          deviceFingerprint: getDeviceFingerprint(),
        }),
      };

      const response = await authApi.refreshToken(refreshData);

      if (response.success && response.data) {
        saveAuthData(response.data);
      } else {
        throw new AuthError("Token refresh failed");
      }
    } catch (error) {
      console.error("Token refresh error:", error);
      clearAuthData();
      throw error;
    }
  };

  const value: AuthContextType = {
    user,
    accessToken,
    isAuthenticated: !!user && !!accessToken,
    isLoading,
    login,
    register,
    logout,
    refreshToken,
  };

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
};

export const useAuth = (): AuthContextType => {
  const context = useContext(AuthContext);
  if (context === undefined) {
    throw new Error("useAuth must be used within an AuthProvider");
  }
  return context;
};

