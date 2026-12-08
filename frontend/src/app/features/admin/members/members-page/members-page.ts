import { Component, inject, signal } from '@angular/core';
import type { PaginationState } from '@tanstack/angular-table';
import { injectQuery } from '@tanstack/angular-query';

import { MembersService } from '../services/members.service';
import { memberQueryKeys } from '../models/member-query-keys';
import { Pagination } from '../../../../shared/components/pagination/pagination';

@Component({
  selector: 'app-members-page',
  standalone: true,
  imports: [Pagination],
  templateUrl: './members-page.html',
})
export class MembersPage {
  private membersService = inject(MembersService);

  pagination = signal<PaginationState>({ pageIndex: 0, pageSize: 10 });

  membersQuery = injectQuery(() => {
    const { pageIndex, pageSize } = this.pagination();
    const page = pageIndex + 1;

    return {
      queryKey: memberQueryKeys.list(page, pageSize),
      queryFn: () => this.membersService.getMembers(page, pageSize),
    };
  });

  onPaginationChange(pagination: PaginationState): void {
    this.pagination.set(pagination);
  }
}
