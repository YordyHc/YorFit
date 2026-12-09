import type { ColumnDef, RowData } from '@tanstack/angular-table';
import type { defaultTableFeatures } from './table.config';

export type AppColumnDef<TData extends RowData> = ColumnDef<typeof defaultTableFeatures, TData>[];
