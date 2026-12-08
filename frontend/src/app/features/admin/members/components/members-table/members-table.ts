import { Component, input, output } from '@angular/core';

import { stockFeatures } from '@tanstack/angular-table';

import type { ColumnDef, PaginationState } from '@tanstack/angular-table';

import type { Member } from '../../models/member.interface';
import { Table } from '../../../../../shared/components/table/table';
import { Pagination } from '../../../../../shared/components/pagination/pagination';

@Component({
  selector: 'app-members-table',
  standalone: true,
  imports: [Table, Pagination],
  templateUrl: './members-table.html',
})
export class MembersTable {
  members = input.required<Member[]>();

  total = input.required<number>();

  pagination = input.required<PaginationState>();

  paginationChange = output<PaginationState>();

  readonly columns: ColumnDef<typeof stockFeatures, Member>[] = [
    {
      accessorKey: 'codigoSocio',
      header: 'Código socio',
    },
    {
      accessorFn: (row) => `${row.persona.nombres} ${row.persona.apellidos}`,
      id: 'nombreCompleto',
      header: 'Socio',
    },
    {
      accessorFn: (row) => formatDate(row.persona.fechaNacimiento),
      id: 'fechaNacimiento',
      header: 'Nacimiento',
    },
    {
      accessorFn: (row) => formatDate(row.fechaIngreso),
      id: 'fechaIngreso',
      header: 'Ingreso',
    },
    {
      accessorFn: (row) => formatDate(row.membresia.fechaInicio),
      id: 'inicioMembresia',
      header: 'Membresía desde',
    },
    {
      accessorFn: (row) => formatDate(row.membresia.fechaFin),
      id: 'finMembresia',
      header: 'Membresía hasta',
    },
    {
      accessorKey: 'membresia.estado',
      header: 'Estado membresía',
    },
    {
      accessorFn: (row) => (row.estado ? 'Activo' : 'Inactivo'),
      id: 'estadoSocio',
      header: 'Estado socio',
    },
  ];
}

function formatDate(value: string): string {
  const date = /^(\d{4})-(\d{2})-(\d{2})/.exec(value);
  return date ? `${date[3]}/${date[2]}/${date[1]}` : value;
}
