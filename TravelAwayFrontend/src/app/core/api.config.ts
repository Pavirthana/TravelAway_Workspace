import { environment } from '../../environments/environment';

declare global {
  interface Window {
    __TRAVELAWAY_API_URL__?: string;
  }
}

function resolveApiBaseUrl(): string {
  if (typeof window !== 'undefined' && typeof window.__TRAVELAWAY_API_URL__ === 'string' && window.__TRAVELAWAY_API_URL__.trim()) {
    return window.__TRAVELAWAY_API_URL__.trim().replace(/\/+$/, '');
  }
  return environment.apiBaseUrl.replace(/\/+$/, '');
}

export const API_BASE_URL = resolveApiBaseUrl();
export const API_TIMEOUT_MS = environment.apiTimeoutMs || 5000;
