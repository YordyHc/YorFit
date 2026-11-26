import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import {
  LucideActivity,
  LucideArrowRight,
  LucideCheck,
  LucideDumbbell,
  LucideTarget,
} from '@lucide/angular';

@Component({
  imports: [
    RouterLink,
    LucideActivity,
    LucideArrowRight,
    LucideCheck,
    LucideDumbbell,
    LucideTarget,
  ],
  selector: 'app-home-page',
  templateUrl: './home-page.html',
})
export class HomePage {}
