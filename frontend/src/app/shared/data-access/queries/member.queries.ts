import { Injectable, inject } from '@angular/core';
import { createCrudQueries } from '../../../core/query/CreateCrudQueries';
import { MemberService } from '../services/member.service';
import type { Member } from '../../../features/admin/members/models/member.model';

@Injectable({
  providedIn: 'root',
})
export class MemberQueries {
  private api = inject(MemberService);

  queries = createCrudQueries<Member>('members', {
    getAll: () => this.api.getAll(),
    getById: (id) => this.api.getById(id),
  });
}
