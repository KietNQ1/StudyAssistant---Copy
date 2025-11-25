// API Configuration
export const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'https://localhost:7145/api';

// Storage Keys
export const STORAGE_KEYS = {
  ACCESS_TOKEN: 'accessToken',
  REFRESH_TOKEN: 'refreshToken',
  USER: 'user',
} as const;

// Auth Configuration
export const AUTH_CONFIG = {
  ENABLE_DEVICE_FINGERPRINT: import.meta.env.VITE_ENABLE_DEVICE_FINGERPRINT === 'true',
  TOKEN_REFRESH_BUFFER: 60, // seconds before expiry to refresh
} as const;

// Routes
export const ROUTES = {
  LOGIN: '/login',
  DASHBOARD: '/dashboard',
  HOME: '/',
} as const;

