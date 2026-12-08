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
      this.queryClient.invalidateQueries({
        queryKey: memberQueryKeys.all,
      });
    },
  }));

  // PUT: Actualizar socio
  updateMember = injectMutation(() => ({
    mutationFn: (variables: { id: string; data: MemberRequest }) =>
      this.membersService.updateMember(variables.id, variables.data),

    onSuccess: () => {
      this.queryClient.invalidateQueries({
        queryKey: memberQueryKeys.all,
      });
    },
  }));

  // DELETE: Eliminar socio
  deleteMember = injectMutation(() => ({
    mutationFn: (id: string) => this.membersService.deleteMember(id),

    onSuccess: () => {
      this.queryClient.invalidateQueries({
        queryKey: memberQueryKeys.all,
      });
    },
  }));
}
