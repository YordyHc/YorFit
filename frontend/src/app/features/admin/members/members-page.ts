import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { LucidePlus, LucideSearch, LucideUsers } from '@lucide/angular';
import {
  AdminMembersMockService,
  type AdminMember,
} from '../../../core/services/admin-members-mock.service';
import { ActionButtonComponent } from '../../../shared/action-button/action-button.component';
import {
  DataTableComponent,
  type DataTableActionEvent,
  type DataTableColumn,
  type DataTableRow,
} from '../../../shared/data-table/data-table.component';
import { ModalComponent } from '../../../shared/modal/modal.component';

type MemberStatusFilter = 'all' | 'active' | 'inactive';
type MemberModalMode = 'create' | 'view' | 'edit' | 'delete';

@Component({
  imports: [
    ActionButtonComponent,
    DataTableComponent,
    LucidePlus,
    LucideSearch,
    LucideUsers,
    ModalComponent,
    ReactiveFormsModule,
  ],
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
  protected readonly memberModalMode = signal<MemberModalMode | null>(null);
  protected readonly selectedMember = signal<AdminMember | null>(null);
  protected readonly submittingMember = signal(false);
  protected readonly memberActionError = signal(false);
  protected readonly memberTableColumns: DataTableColumn[] = [
    { key: 'name', label: 'Nombre' },
    { key: 'email', label: 'Correo electrónico' },
    { key: 'memberCode', label: 'Código de socio' },
    { key: 'joinedAt', label: 'Fecha de ingreso' },
    { key: 'status', label: 'Estado' },
  ];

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
  protected readonly memberTableRows = computed<DataTableRow[]>(() =>
    this.filteredMembers().map((member) => ({
      id: member.id,
      label: member.name,
      values: {
        name: member.name,
        email: member.email,
        memberCode: member.memberCode,
        joinedAt: member.joinedAt,
        status: member.active ? 'Activo' : 'Inactivo',
      },
    })),
  );
  protected readonly memberModalTitle = computed(() => {
    switch (this.memberModalMode()) {
      case 'create':
        return 'Agregar miembro';
      case 'view':
        return 'Detalle del miembro';
      case 'edit':
        return 'Editar miembro';
      case 'delete':
        return 'Eliminar miembro';
      default:
        return '';
    }
  });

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
    this.selectedMember.set(null);
    this.memberForm.reset();
    this.memberActionError.set(false);
    this.memberModalMode.set('create');
  }

  protected closeMemberModal(): void {
    this.memberModalMode.set(null);
    this.selectedMember.set(null);
    this.memberForm.reset();
    this.memberActionError.set(false);
    this.submittingMember.set(false);
  }

  protected handleMemberAction(event: DataTableActionEvent): void {
    const member = this.members()?.find((current) => current.id === event.rowId);
    if (!member) {
      return;
    }

    this.selectedMember.set(member);
    this.memberActionError.set(false);
    if (event.action === 'edit') {
      this.memberForm.reset({ name: member.name, email: member.email });
    }
    this.memberModalMode.set(event.action);
  }

  protected createMember(): void {
    if (this.memberForm.invalid || this.submittingMember()) {
      this.memberForm.markAllAsTouched();
      return;
    }

    this.submittingMember.set(true);
    this.memberActionError.set(false);
    this.membersService.addMember(this.memberForm.getRawValue()).subscribe({
      next: (member) => {
        this.members.update((current) => {
          const currentMembers = current ?? [];
          return currentMembers.some((existing) => existing.id === member.id)
            ? currentMembers
            : [member, ...currentMembers];
        });
        this.closeMemberModal();
      },
      error: () => {
        this.memberActionError.set(true);
        this.submittingMember.set(false);
      },
    });
  }

  protected updateMember(): void {
    const member = this.selectedMember();
    if (!member || this.memberForm.invalid || this.submittingMember()) {
      this.memberForm.markAllAsTouched();
      return;
    }

    this.submittingMember.set(true);
    this.memberActionError.set(false);
    this.membersService.updateMember(member.id, this.memberForm.getRawValue()).subscribe({
      next: (updatedMember) => {
        this.members.update((current) =>
          current?.map((existing) =>
            existing.id === updatedMember.id ? updatedMember : existing,
          ) ?? [],
        );
        this.closeMemberModal();
      },
      error: () => {
        this.memberActionError.set(true);
        this.submittingMember.set(false);
      },
    });
  }

  protected deleteMember(): void {
    const member = this.selectedMember();
    if (!member || this.submittingMember()) {
      return;
    }

    this.submittingMember.set(true);
    this.memberActionError.set(false);
    this.membersService.deleteMember(member.id).subscribe({
      next: () => {
        this.members.update((current) =>
          current?.filter((existing) => existing.id !== member.id) ?? [],
        );
        this.closeMemberModal();
      },
      error: () => {
        this.memberActionError.set(true);
        this.submittingMember.set(false);
      },
    });
  }
}
