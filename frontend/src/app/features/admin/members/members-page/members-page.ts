import { Component, computed, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';

import { injectQuery } from '@tanstack/angular-query-experimental';

import type { PaginationState } from '@tanstack/angular-table';

import { MembersService } from '../services/members.service';
import { MembersTable } from '../components/members-table/members-table';

@Component({
  selector: 'app-members-page',
  standalone: true,
  imports: [MembersTable],
  templateUrl: './members-page.html',
})
export class MembersPage {
  private readonly membersService = inject(MembersService);

  readonly pagination = signal<PaginationState>({
    pageIndex: 0,
    pageSize: 10,
  });

  readonly searchTerm = signal('');

  readonly membersQuery = injectQuery(() => ({
    queryKey: ['members'],
    queryFn: () => firstValueFrom(this.membersService.getAll()),
  }));

  readonly filteredMembers = computed(() => {
    const members = this.membersQuery.data() ?? [];
    const searchTerm = this.searchTerm().trim().toLocaleLowerCase();

    if (!searchTerm) {
      return members;
    }

    return members.filter((member) =>
      [
        member.codigoSocio,
        member.persona.nombres,
        member.persona.apellidos,
        member.persona.fechaNacimiento,
        member.fechaIngreso,
        member.membresia.fechaInicio,
        member.membresia.fechaFin,
        member.membresia.estado,
        member.estado ? 'activo' : 'inactivo',
      ]
        .join(' ')
        .toLocaleLowerCase()
        .includes(searchTerm),
    );
  });

  readonly paginatedMembers = computed(() => {
    const members = this.filteredMembers();
    const { pageIndex, pageSize } = this.pagination();
    const start = pageIndex * pageSize;

    return {
      data: members.slice(start, start + pageSize),
      total: members.length,
    };
  });

  onPaginationChange(value: PaginationState): void {
    this.pagination.set(value);
  }

  onSearchChange(event: Event): void {
    this.searchTerm.set((event.target as HTMLInputElement).value);
    this.pagination.update((pagination) => ({ ...pagination, pageIndex: 0 }));
  }
}
