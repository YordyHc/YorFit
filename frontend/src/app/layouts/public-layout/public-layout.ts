import { Component, signal } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import {
  LucideArrowUpRight,
  LucideDumbbell,
  LucideMenu,
  LucideX,
} from '@lucide/angular';

@Component({
  imports: [
    RouterLink,
    RouterOutlet,
    LucideArrowUpRight,
    LucideDumbbell,
    LucideMenu,
    LucideX,
  ],
  selector: 'app-public-layout',
  templateUrl: './public-layout.html',
})
export class PublicLayout {
  protected readonly menuOpen = signal(false);

  protected closeMenu(): void {
    this.menuOpen.set(false);
  }

  protected toggleMenu(): void {
    this.menuOpen.update((isOpen) => !isOpen);
  }
}
