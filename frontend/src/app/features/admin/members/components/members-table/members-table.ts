{
  /*import { Component, input, output } from '@angular/core';

import type { PaginationState } from '@tanstack/angular-table';

import { Table } from '../../../../../shared/components/table/table';
import { Pagination } from '../../../../../shared/components/pagination/pagination';
import { formatDate, formatDateTime } from '../../../../../shared/utils/date-formatters';
import { formatBoolean } from '../../../../../shared/utils/value-formatters';

import type { AppColumnDef } from '../../../../../shared/components/table/table.types';
import type { MemberListItem } from '../../models/member.interface';

@Component({
  selector: 'app-members-table',
  standalone: true,
  imports: [Table, Pagination],
  templateUrl: './members-table.html',
})
export class MembersTable {
  members = input.required<MemberListItem[]>();
  pagination = input.required<PaginationState>();
  total = input.required<number>();

  paginationChange = output<PaginationState>();

  readonly columns: AppColumnDef<MemberListItem> = [
    {
      accessorKey: 'codigoSocio',
      header: 'Código',
    },
    {
      accessorFn: (row) => row.persona.nombres,
      id: 'nombres',
      header: 'Nombres',
    },
    {
      accessorFn: (row) => row.persona.apellidos,
      id: 'apellidos',
      header: 'Apellidos',
    },
    {
      accessorFn: (row) => row.persona.fechaNacimiento,
      id: 'fechaNacimiento',
      header: 'Fecha de nacimiento',
      cell: ({ getValue }) => formatDate(getValue()),
    },
    {
      accessorKey: 'fechaIngreso',
      header: 'Fecha de ingreso',
      cell: ({ getValue }) => formatDateTime(getValue()),
    },
    {
      accessorKey: 'estado',
      header: 'Estado del socio',
      cell: ({ getValue }) => formatBoolean(getValue(), 'Activo', 'Inactivo'),
    },
    {
      accessorFn: (row) => row.membresia.fechaInicio,
      id: 'fechaInicio',
      header: 'Inicio de membresía',
      cell: ({ getValue }) => formatDate(getValue()),
    },
    {
      accessorFn: (row) => row.membresia.fechaFin,
      id: 'fechaFin',
      header: 'Fin de membresía',
      cell: ({ getValue }) => formatDate(getValue()),
    },
    {
      accessorFn: (row) => row.membresia.estado,
      id: 'estadoMembresia',
      header: 'Estado de membresía',
    },
  ];

  onPaginationChange(value: PaginationState): void {
    this.paginationChange.emit(value);
  }
}
*/
}
