import { ApplicationConfig } from '@angular/core';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { mockApiInterceptor } from './core/interceptors/mock-api.interceptor';

import { provideRouter } from '@angular/router';
import { routes } from './app.routes';

import { provideTanStackQuery, QueryClient } from '@tanstack/angular-query';

export const appConfig: ApplicationConfig = {
  providers: [
    provideHttpClient(withInterceptors([mockApiInterceptor])),
    provideRouter(routes),
    provideTanStackQuery(
      () =>
        new QueryClient({
          defaultOptions: {
            queries: {
              staleTime: 1000 * 60 * 5,
              retry: 1,
              refetchOnWindowFocus: false,
            },
          },
        }),
    ),
  ],
};
