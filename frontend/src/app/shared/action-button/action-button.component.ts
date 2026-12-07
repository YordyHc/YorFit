import { Component, input, output } from '@angular/core';

export type ActionButtonVariant = 'primary' | 'secondary' | 'danger';

@Component({
  selector: 'app-action-button',
  host: { class: 'inline-flex' },
  template: `
    <button
      [class]="buttonClasses"
      [disabled]="disabled()"
      [type]="type()"
      (click)="clicked.emit()"
    >
      <ng-content />
    </button>
  `,
})
export class ActionButtonComponent {
  readonly variant = input<ActionButtonVariant>('primary');
  readonly type = input<'button' | 'submit'>('button');
  readonly disabled = input(false);
  readonly clicked = output<void>();

  protected get buttonClasses(): string {
    const variantClasses = {
      primary:
        'bg-[var(--color-primary)] text-[var(--color-primary-contrast)] hover:enabled:brightness-105',
      secondary:
        'border-[var(--color-border)] bg-[var(--color-surface)] text-[var(--color-text-muted)] hover:enabled:bg-[var(--color-surface-raised)] hover:enabled:text-[var(--color-text)]',
      danger: 'bg-[var(--color-danger)] text-white hover:enabled:brightness-105',
    }[this.variant()];

    return `inline-flex min-h-9 items-center justify-center gap-[7px] rounded-[7px] border border-transparent px-3 font-[inherit] text-[11px] font-[650] transition-[background-color,border-color,opacity] duration-[140ms] enabled:cursor-pointer disabled:cursor-not-allowed disabled:opacity-[0.55] ${variantClasses}`;
  }
}
