import { ApplicationConfig } from '@angular/core';

import { provideHttpClient } from '@angular/common/http';

import { provideRouter } from '@angular/router';

import { provideTanStackQuery } from '@tanstack/angular-query-experimental';

import { API_URL, API_CONFIG } from './core/config/api.config';

import { queryClient } from './core/providers/query-client.config';
import { routes } from './app.routes';

export const appConfig: ApplicationConfig = {
  providers: [
    provideHttpClient(),
    provideRouter(routes),

    provideTanStackQuery(queryClient),

    {
      provide: API_URL,
      useValue: API_CONFIG.baseUrl,
    },
  ],
};
