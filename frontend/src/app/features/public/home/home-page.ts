import { Component } from '@angular/core';
import {
  LucideActivity,
  LucideArrowRight,
  LucideCheck,
  LucideDumbbell,
  LucideTarget,
} from '@lucide/angular';

@Component({
  imports: [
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
