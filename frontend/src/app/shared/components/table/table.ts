import { Component, input } from '@angular/core';

import { injectTable, stockFeatures, FlexRender } from '@tanstack/angular-table';

import type { ColumnDef, RowData } from '@tanstack/angular-table';

@Component({
  selector: 'app-table',
  standalone: true,
  imports: [FlexRender],
  templateUrl: './table.html',
})
export class Table<TData extends RowData> {
  data = input.required<TData[]>();

  columns = input.required<ColumnDef<typeof stockFeatures, TData>[]>();

  ariaLabel = input('Datos');

  readonly table = injectTable(() => ({
    features: stockFeatures,
    data: this.data(),
    columns: this.columns(),
  }));
}
