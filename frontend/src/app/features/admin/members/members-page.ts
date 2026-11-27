import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { LucideSearch, LucideUsers } from '@lucide/angular';
import {
  AdminMembersMockService,
  type AdminMember,
} from '../../../core/services/admin-members-mock.service';

type MemberStatusFilter = 'all' | 'active' | 'inactive';

@Component({
  imports: [LucideSearch, LucideUsers],
  selector: 'app-members-page',
  styleUrl: './members-page.scss',
  templateUrl: './members-page.html',
})
export class MembersPage implements OnInit {
  private readonly membersService = inject(AdminMembersMockService);
  protected readonly members = signal<AdminMember[] | null>(null);
  protected readonly search = signal('');
  protected readonly statusFilter = signal<MemberStatusFilter>('all');
  protected readonly loading = signal(true);
  protected readonly error = signal(false);

  protected readonly filteredMembers = computed(() => {
    const query = this.search().trim().toLocaleLowerCase();
    const status = this.statusFilter();

    return (this.members() ?? []).filter((member) => {
      const matchesSearch =
        query.length === 0 ||
        member.name.toLocaleLowerCase().includes(query) ||
        member.email.toLocaleLowerCase().includes(query) ||
        member.memberCode.toLocaleLowerCase().includes(query);
      const matchesStatus =
        status === 'all' ||
        (status === 'active' && member.active) ||
        (status === 'inactive' && !member.active);

      return matchesSearch && matchesStatus;
    });
  });

  protected readonly activeCount = computed(
    () => this.members()?.filter((member) => member.active).length ?? 0,
  );
  protected readonly inactiveCount = computed(
    () => this.members()?.filter((member) => !member.active).length ?? 0,
  );

  ngOnInit(): void {
    this.membersService.getMembers().subscribe({
      next: (members) => {
        this.members.set(members);
        this.loading.set(false);
      },
      error: () => {
        this.error.set(true);
        this.loading.set(false);
      },
    });
  }

  protected updateSearch(event: Event): void {
    if (event.target instanceof HTMLInputElement) {
      this.search.set(event.target.value);
    }
  }

  protected updateStatusFilter(event: Event): void {
    if (!(event.target instanceof HTMLSelectElement)) {
      return;
    }

    const value = event.target.value;
    if (value === 'all' || value === 'active' || value === 'inactive') {
      this.statusFilter.set(value);
    }
  }
}
