import { Injectable, inject } from '@angular/core';
import { createCrudMutations } from '../../../core/query/CreateCrudMutations';
import { MemberService } from '../services/member.service';
import type {
  Member,
  CreateMemberDto,
  UpdateMemberDto,
} from '../../../features/admin/members/models/member.model';
import { createQueryKeys } from '../../../core/query/CreateQueryKeys';

@Injectable({
  providedIn: 'root',
})
export class MemberMutations {
  private api = inject(MemberService);

  mutations = createCrudMutations<Member, CreateMemberDto, UpdateMemberDto>(
    createQueryKeys('members'),
    {
      create: (dto) => this.api.create(dto),

      update: (id, dto) => this.api.update(id, dto),

      delete: (id) => this.api.delete(id),
    },
  );
}
