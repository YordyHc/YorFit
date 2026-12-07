import { Component } from '@angular/core';
import { MembersTable } from '../components/members-table/members-table';
@Component({
  imports: [MembersTable],
  selector: 'app-members-page',
  templateUrl: './members-page.html',
})
export class MembersPage {}
