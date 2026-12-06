import { Component, input, output } from '@angular/core';
import { LucideEye, LucidePencil, LucideTrash2 } from '@lucide/angular';

export interface DataTableColumn {
  key: string;
  label: string;
}

export interface DataTableRow {
  id: string;
  label: string;
  values: Record<string, string>;
}

export interface DataTableActionEvent {
  action: 'view' | 'edit' | 'delete';
  rowId: string;
}

@Component({
  imports: [LucideEye, LucidePencil, LucideTrash2],
  selector: 'app-data-table',
  templateUrl: './data-table.component.html',
  styleUrl: './data-table.component.scss',
})
export class DataTableComponent {
  readonly columns = input.required<readonly DataTableColumn[]>();
  readonly rows = input.required<readonly DataTableRow[]>();
  readonly actions = input<readonly DataTableActionEvent['action'][]>([
    'view',
    'edit',
    'delete',
  ]);
  readonly actionSelected = output<DataTableActionEvent>();

  protected selectAction(action: DataTableActionEvent['action'], row: DataTableRow): void {
    this.actionSelected.emit({ action, rowId: row.id });
  }
}
