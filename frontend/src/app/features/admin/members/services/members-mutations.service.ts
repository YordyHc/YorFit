import { Injectable, inject } from '@angular/core';

import { injectMutation, QueryClient } from '@tanstack/angular-query';

import { MembersService } from './members.service';
import { MemberRequest } from '../models/member-request.model';
import { memberQueryKeys } from '../models/member-query-keys';

@Injectable({
  providedIn: 'root',
})
export class MembersMutationsService {
  private membersService = inject(MembersService);
  private queryClient = inject(QueryClient);

  // POST: Registrar socio
  createMember = injectMutation(() => ({
    mutationFn: (data: MemberRequest) => this.membersService.createMember(data),

    onSuccess: () => {
      return this.queryClient.invalidateQueries({
        queryKey: memberQueryKeys.all,
      });
    },
  }));

  // DELETE: Eliminar socio
  deleteMember = injectMutation(() => ({
    mutationFn: (id: string) => this.membersService.deleteMember(id),

    onSuccess: () => {
      return this.queryClient.invalidateQueries({
        queryKey: memberQueryKeys.all,
      });
    },
  }));
}
