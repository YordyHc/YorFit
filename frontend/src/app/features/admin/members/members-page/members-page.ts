import { Component, inject, signal } from '@angular/core';

import type { PaginationState } from '@tanstack/angular-table';
import { injectQuery } from '@tanstack/angular-query';

import { MembersService } from '../services/members.service';
import { memberQueryKeys } from '../models/member-query-keys';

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

  readonly membersQuery = injectQuery(() => {
    const { pageIndex, pageSize } = this.pagination();
    const page = pageIndex + 1;

    return {
      queryKey: memberQueryKeys.list(page, pageSize),
      queryFn: () => this.membersService.listMembers(page, pageSize),
    };
  });

  onPaginationChange(pagination: PaginationState): void {
    this.pagination.set(pagination);
  }
}
