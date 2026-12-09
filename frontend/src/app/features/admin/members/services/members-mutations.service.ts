import { Injectable, inject } from '@angular/core';

import { injectMutation, QueryClient } from '@tanstack/angular-query';

import { MembersService } from './members.service';
import type { CreateMemberRequest } from '../models/create-member-request.model';
import { memberQueryKeys } from '../models/member-query-keys';

@Injectable({
  providedIn: 'root',
})
export class MembersMutationsService {
  private readonly membersService = inject(MembersService);
  private readonly queryClient = inject(QueryClient);

  readonly createMember = injectMutation(() => ({
    mutationFn: (data: CreateMemberRequest) => this.membersService.createMember(data),

    onSuccess: () => {
      return this.queryClient.invalidateQueries({
        queryKey: memberQueryKeys.all,
      });
    },
  }));

  readonly deleteMember = injectMutation(() => ({
    mutationFn: (id: string) => this.membersService.deleteMember(id),

    onSuccess: () => {
      return this.queryClient.invalidateQueries({
        queryKey: memberQueryKeys.all,
      });
    },
  }));
}
