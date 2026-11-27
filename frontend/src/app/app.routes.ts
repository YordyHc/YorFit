import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: 'admin',
    loadComponent: () =>
      import('./layouts/admin-layout/admin-layout').then(
        (component) => component.AdminLayout,
      ),
    children: [
      {
        path: '',
        loadComponent: () =>
          import('./features/admin/dashboard/dashboard-page').then(
            (component) => component.DashboardPage,
          ),
      },
      {
        path: 'members',
        loadComponent: () =>
          import('./features/admin/members/members-page').then(
            (component) => component.MembersPage,
          ),
      },
    ],
  },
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
