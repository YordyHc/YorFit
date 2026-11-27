import { CurrencyPipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import {
  LucideActivity,
  LucideArrowDownRight,
  LucideArrowUpRight,
  LucideCalendarDays,
  LucideCircleDollarSign,
  LucideClock3,
  LucideUsers,
} from '@lucide/angular';
import { AdminDashboardMockService } from '../../../core/services/admin-dashboard-mock.service';
import type { AdminDashboardData } from '../../../core/services/admin-dashboard-mock.service';

@Component({
  imports: [
    CurrencyPipe,
    LucideActivity,
    LucideArrowDownRight,
    LucideArrowUpRight,
    LucideCalendarDays,
    LucideCircleDollarSign,
    LucideClock3,
    LucideUsers,
  ],
  selector: 'app-dashboard-page',
  styleUrl: './dashboard-page.scss',
  templateUrl: './dashboard-page.html',
})
export class DashboardPage implements OnInit {
  private readonly dashboardService = inject(AdminDashboardMockService);
  protected readonly dashboard = signal<AdminDashboardData | null>(null);
  protected readonly loading = signal(true);
  protected readonly error = signal(false);

  ngOnInit(): void {
    this.dashboardService.getDashboard().subscribe({
      next: (data) => {
        this.dashboard.set(data);
        this.loading.set(false);
      },
      error: () => {
        this.error.set(true);
        this.loading.set(false);
      },
    });
  }
}
