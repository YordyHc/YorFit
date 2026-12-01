import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { LucidePlus, LucideSearch, LucideUsers } from '@lucide/angular';
import {
  AdminMembersMockService,
  type AdminMember,
} from '../../../core/services/admin-members-mock.service';
import { ModalComponent } from '../../../shared/modal/modal.component';

type MemberStatusFilter = 'all' | 'active' | 'inactive';

@Component({
  imports: [LucidePlus, LucideSearch, LucideUsers, ModalComponent, ReactiveFormsModule],
  selector: 'app-members-page',
  styleUrl: './members-page.scss',
  templateUrl: './members-page.html',
})
export class MembersPage implements OnInit {
  private readonly membersService = inject(AdminMembersMockService);
  private readonly formBuilder = inject(FormBuilder);
  protected readonly memberForm = this.formBuilder.nonNullable.group({
    name: ['', [Validators.required, Validators.pattern(/\S/), Validators.maxLength(100)]],
    email: ['', [Validators.required, Validators.email]],
  });
  protected readonly members = signal<AdminMember[] | null>(null);
  protected readonly search = signal('');
  protected readonly statusFilter = signal<MemberStatusFilter>('all');
  protected readonly loading = signal(true);
  protected readonly error = signal(false);
  protected readonly addMemberModalOpen = signal(false);
  protected readonly submittingMember = signal(false);
  protected readonly createMemberError = signal(false);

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

  protected openAddMemberModal(): void {
    this.createMemberError.set(false);
    this.addMemberModalOpen.set(true);
  }

  protected closeAddMemberModal(): void {
    this.addMemberModalOpen.set(false);
    this.memberForm.reset();
    this.createMemberError.set(false);
  }

  protected createMember(): void {
    if (this.memberForm.invalid || this.submittingMember()) {
      this.memberForm.markAllAsTouched();
      return;
    }

    this.submittingMember.set(true);
    this.createMemberError.set(false);
    this.membersService.addMember(this.memberForm.getRawValue()).subscribe({
      next: (member) => {
        this.members.update((current) => {
          const currentMembers = current ?? [];
          return currentMembers.some((existing) => existing.id === member.id)
            ? currentMembers
            : [member, ...currentMembers];
        });
        this.submittingMember.set(false);
        this.closeAddMemberModal();
      },
      error: () => {
        this.createMemberError.set(true);
        this.submittingMember.set(false);
      },
    });
  }
}
