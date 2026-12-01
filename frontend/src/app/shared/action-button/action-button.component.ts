import { Component, input, output } from '@angular/core';

export type ActionButtonVariant = 'primary' | 'secondary' | 'danger';

@Component({
  selector: 'app-action-button',
  template: `
    <button
      class="action-button"
      [class.button-primary]="variant() === 'primary'"
      [class.button-secondary]="variant() === 'secondary'"
      [class.button-danger]="variant() === 'danger'"
      [disabled]="disabled()"
      [type]="type()"
      (click)="clicked.emit()"
    >
      <ng-content />
    </button>
  `,
  styleUrl: './action-button.component.scss',
})
export class ActionButtonComponent {
  readonly variant = input<ActionButtonVariant>('primary');
  readonly type = input<'button' | 'submit'>('button');
  readonly disabled = input(false);
  readonly clicked = output<void>();
}
