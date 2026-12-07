import { Component } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-table',
  templateUrl: './table.html',
})
export class Table {}

/*

// app.ts
import { ChangeDetectionStrategy, Component, signal } from '@angular/core';
import { FlexRender, injectTable, tableFeatures } from '@tanstack/angular-table';
import type { ColumnDef } from '@tanstack/angular-table';

// 1. Define the shape of your data
type Person = {
  firstName: string;
  lastName: string;
  age: number;
};

// 2. Create some data with a stable reference
const defaultData: Array<Person> = [
  { firstName: 'tanner', lastName: 'linsley', age: 24 },
  { firstName: 'tandy', lastName: 'miller', age: 40 },
  { firstName: 'joe', lastName: 'dirte', age: 45 },
];

// 3. New in v9: declare which features this table uses (none yet)
const features = tableFeatures({});

// 4. Define your columns
const columns: Array<ColumnDef<typeof features, Person>> = [
  {
    accessorKey: 'firstName', // accessorKey shorthand
    header: 'First Name',
    cell: (info) => info.getValue(),
  },
  {
    accessorFn: (row) => row.lastName, // accessorFn alternative with a custom id
    id: 'lastName',
    header: () => 'Last Name',
    cell: (info) => info.getValue<string>(),
  },
  {
    accessorKey: 'age',
    header: () => 'Age',
  },
];

@Component({
  selector: 'app-table',
  imports: [FlexRender],
  templateUrl: './table.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Table {
  // 5. Own the data with a signal so updates flow into the table
  readonly data = signal<Array<Person>>([...defaultData]);

  // 6. Create the table instance
  readonly table = injectTable(() => ({
    key: 'person-table', // registers this table with the devtools
    features,
    columns,
    data: this.data(),
  }));
}
*/
