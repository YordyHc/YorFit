import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: 'login',
    loadComponent: () =>
      import('./features/auth/login/login-page').then(
        (component) => component.LoginPage,
      ),
  },
  {
    path: '',
    loadComponent: () =>
      import('./layouts/public-layout/public-layout').then(
        (component) => component.PublicLayout,
      ),
    children: [
      {
        path: '',
        loadComponent: () =>
          import('./features/public/home/home-page').then(
            (component) => component.HomePage,
          ),
      },
    ],
  },
];
