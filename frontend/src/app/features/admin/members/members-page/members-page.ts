import { Component, inject } from '@angular/core';
import { injectQuery } from '@tanstack/angular-query';
import { MembersService } from '../services/members.service';

@Component({
  selector: 'app-members-page',
  standalone: true,
  templateUrl: './members-page.html',
})
export class MembersPage {
  private membersService = inject(MembersService);

  membersQuery = injectQuery(() => ({
    queryKey: ['members'],
    queryFn: () => this.membersService.getMembers()
  }));
}
