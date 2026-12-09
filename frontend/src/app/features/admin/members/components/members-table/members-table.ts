import { Component, input, output } from '@angular/core';

import type { PaginationState } from '@tanstack/angular-table';

import { Table } from '../../../../../shared/components/table/table';
import { Pagination } from '../../../../../shared/components/pagination/pagination';

import type { AppColumnDef } from '../../../../../shared/components/table/table.types';
import type { Member } from '../../models/member.interface';

@Component({
  selector: 'app-members-table',
  standalone: true,
  imports: [Table, Pagination],
  templateUrl: './members-table.html',
})
export class MembersTable {
  members = input.required<Member[]>();
  pagination = input.required<PaginationState>();
  total = input.required<number>();

  paginationChange = output<PaginationState>();

  readonly columns: AppColumnDef<Member> = [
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
    },
    {
      accessorKey: 'fechaIngreso',
      header: 'Fecha de ingreso',
    },
    {
      accessorKey: 'estado',
      header: 'Estado del socio',
    },
    {
      accessorFn: (row) => row.membresia.fechaInicio,
      id: 'fechaInicio',
      header: 'Inicio de membresía',
    },
    {
      accessorFn: (row) => row.membresia.fechaFin,
      id: 'fechaFin',
      header: 'Fin de membresía',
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
