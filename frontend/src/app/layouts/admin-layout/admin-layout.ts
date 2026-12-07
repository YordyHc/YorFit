import { DOCUMENT } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import {
  LucideActivity,
  LucideBell,
  LucideCreditCard,
  LucideDumbbell,
  LucideLayoutDashboard,
  LucideMenu,
  LucideMoon,
  LucideSettings,
  LucideSun,
  LucideUsers,
  LucideX,
} from '@lucide/angular';

@Component({
  imports: [
    RouterLink,
    RouterLinkActive,
    RouterOutlet,
    LucideActivity,
    LucideBell,
    LucideCreditCard,
    LucideDumbbell,
    LucideLayoutDashboard,
    LucideMenu,
    LucideMoon,
    LucideSettings,
    LucideSun,
    LucideUsers,
    LucideX,
  ],
  host: { class: 'block min-h-screen' },
  selector: 'app-admin-layout',
  templateUrl: './admin-layout.html',
})
export class AdminLayout {
  private readonly document = inject(DOCUMENT);
  protected readonly isDark = signal(true);
  protected readonly sidebarOpen = signal(false);

  constructor() {
    this.document.documentElement.setAttribute('data-theme', 'dark');
  }

  protected toggleTheme(): void {
    this.isDark.update((isDark) => !isDark);
    this.document.documentElement.setAttribute(
      'data-theme',
      this.isDark() ? 'dark' : 'light',
    );
  }

  protected toggleSidebar(): void {
    this.sidebarOpen.update((isOpen) => !isOpen);
  }

  protected closeSidebar(): void {
    this.sidebarOpen.set(false);
  }
}
