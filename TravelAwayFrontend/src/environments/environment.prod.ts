/**
 * Production environment configuration.
 * Replace apiBaseUrl with your deployed HTTPS API origin (e.g., Azure App Service, Render, or Railway)
 * or inject window.__TRAVELAWAY_API_URL__ at runtime via your hosting platform.
 */
export const environment = {
  production: true,
  apiBaseUrl: 'https://api.travelaway.app/api',
  apiTimeoutMs: 5000,
  appVersion: '2.0.0-pwa'
};
