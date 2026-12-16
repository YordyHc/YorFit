import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: 'admin',
    loadComponent: () =>
      import('./layouts/admin-layout/main-layout/main-layout').then(
        (component) => component.MainLayout,
      ),
    children: [
      {
        path: '',
        loadComponent: () =>
          import('./features/admin/dashboard/dashboard-page/dashboard-page').then(
            (component) => component.DashboardPage,
          ),
      },
      {
        path: 'members',
        loadComponent: () =>
          import('./features/admin/members/members-page/members-page').then(
            (component) => component.MembersPage,
          ),
      },
      {
        path: 'employees',
        loadComponent: () =>
          import('./features/admin/employees/employees-page/employees-page').then(
            (component) => component.EmployeesPage,
          ),
      },
      {
        path: 'communications',
        loadComponent: () =>
          import('./features/admin/communications/communications-page/communications-page').then(
            (component) => component.CommunicationsPage,
          ),
      },
      {
        path: 'promotions',
        loadComponent: () =>
          import('./features/admin/promotions/promotions-page/promotions-page').then(
            (component) => component.PromotionsPage,
          ),
      },
      {
        path: 'plans',
        loadComponent: () =>
          import('./features/admin/plans/plans-page/plans-page').then(
            (component) => component.PlansPage,
          ),
      },
      {
        path: 'audit',
        loadComponent: () =>
          import('./features/admin/audit/audit-page/audit-page').then(
            (component) => component.AuditPage,
          ),
      },
    ],
  },
  {
    path: 'login',
    loadComponent: () =>
      import('./features/auth/auth-page/auth-page').then((component) => component.AuthPage),
  },
  {
    path: '',
    loadComponent: () =>
      import('./layouts/public-layout/main-layout/main-layout').then(
        (component) => component.MainLayout,
      ),
    children: [
      {
        path: '',
        loadComponent: () =>
          import('./features/public/home/home-page/home-page').then(
            (component) => component.HomePage,
          ),
      },
      {
        path: 'promotions',
        loadComponent: () =>
          import('./features/public/promotions/promotion-page/promotion-page').then(
            (component) => component.PromotionPage,
          ),
      },
    ],
  },
];
