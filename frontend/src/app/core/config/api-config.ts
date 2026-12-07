import { DOCUMENT } from '@angular/common';
import { InjectionToken, inject, isDevMode } from '@angular/core';

interface YorFitRuntimeConfig {
  apiUrl: string;
}

declare global {
  interface Window {
    __YORFIT_CONFIG__?: YorFitRuntimeConfig;
  }
}

export const API_BASE_URL = new InjectionToken<string>('API_BASE_URL', {
  providedIn: 'root',
  factory: () => {
    const apiUrl = inject(DOCUMENT).defaultView?.__YORFIT_CONFIG__?.apiUrl;

    if (!apiUrl) {
      if (isDevMode()) {
        return '/api';
      }

      throw new Error('API base URL is missing. Check frontend/.env and restart the app.');
    }

    return apiUrl;
  },
});
