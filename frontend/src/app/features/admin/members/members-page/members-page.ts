import { Component, inject } from '@angular/core';
import { injectQuery } from '@tanstack/angular-query';
import { MemberQueries } from '../../../../shared/data-access/queries/member.queries';
//import { MembersTable } from '../components/members-table/members-table';

@Component({
  selector: 'app-members-page',
  standalone: true,
  imports: [],
  templateUrl: './members-page.html',
})
export class MembersPage {
  private memberQueries = inject(MemberQueries);

  membersQuery = injectQuery(() => this.memberQueries.queries.all());

  member5Query = injectQuery(() => this.memberQueries.queries.detail('5'));
}
