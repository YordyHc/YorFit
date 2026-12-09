import { Component, input } from '@angular/core';

import { FlexRender, injectTable } from '@tanstack/angular-table';

import type { RowData } from '@tanstack/angular-table';

import { defaultTableFeatures } from './table.config';
import type { AppColumnDef } from './table.types';
import { formatBoolean } from '../../utils/value-formatters';

@Component({
  selector: 'app-table',
  standalone: true,
  imports: [FlexRender],
  templateUrl: './table.html',
})
export class Table<TData extends RowData> {
  data = input.required<TData[]>();

  columns = input.required<AppColumnDef<TData>>();

  readonly table = injectTable<typeof defaultTableFeatures, TData>(() => ({
    features: defaultTableFeatures,
    columns: this.columns(),
    data: this.data(),
  }));

  isBooleanValue(value: unknown): value is boolean {
    return typeof value === 'boolean';
  }

  formatBooleanValue(value: unknown): string {
    return formatBoolean(value);
  }

  isMissingValue(value: unknown): boolean {
    return (
      value === null ||
      value === undefined ||
      (typeof value === 'string' && value.trim() === '')
    );
  }
}
