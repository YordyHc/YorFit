import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { LucideSearch, LucideUsers } from '@lucide/angular';
import {
  AdminMembersService,
  type Member,
  type MemberDetail,
} from '../../../core/services/admin-members.service';
import {
  DataTableComponent,
  type DataTableActionEvent,
  type DataTableColumn,
  type DataTableRow,
} from '../../../shared/data-table/data-table.component';
import { ModalComponent } from '../../../shared/modal/modal.component';

type MemberStatusFilter = 'all' | 'active' | 'inactive';
type MemberModalMode = 'view' | 'delete';

@Component({
  imports: [
    DataTableComponent,
    LucideSearch,
    LucideUsers,
    ModalComponent,
  ],
  selector: 'app-members-page',
  styleUrl: './members-page.scss',
  templateUrl: './members-page.html',
})
export class MembersPage implements OnInit {
  private readonly membersService = inject(AdminMembersService);
  private readonly requestedMemberId = signal<string | null>(null);
  protected readonly members = signal<Member[] | null>(null);
  protected readonly search = signal('');
  protected readonly statusFilter = signal<MemberStatusFilter>('all');
  protected readonly loading = signal(true);
  protected readonly error = signal(false);
  protected readonly memberModalMode = signal<MemberModalMode | null>(null);
  protected readonly selectedMember = signal<Member | MemberDetail | null>(null);
  protected readonly submittingMember = signal(false);
  protected readonly loadingMemberDetails = signal(false);
  protected readonly memberActionError = signal(false);
  protected readonly memberTableActions = ['view', 'delete'] as const;
  protected readonly memberTableColumns: DataTableColumn[] = [
    { key: 'nombre', label: 'Nombre' },
    { key: 'codigoSocio', label: 'Código de socio' },
    { key: 'fechaIngreso', label: 'Fecha de ingreso' },
    { key: 'membresia', label: 'Membresía' },
    { key: 'estadoSocio', label: 'Estado del socio' },
  ];

  protected readonly filteredMembers = computed(() => {
    const query = this.search().trim().toLocaleLowerCase();
    const status = this.statusFilter();

    return (this.members() ?? []).filter((member) => {
      const matchesSearch =
        query.length === 0 ||
        member.codigoSocio.toLocaleLowerCase().includes(query) ||
        this.getMemberName(member).toLocaleLowerCase().includes(query);
      const matchesStatus =
        status === 'all' ||
        (status === 'active' && member.estado) ||
        (status === 'inactive' && !member.estado);

      return matchesSearch && matchesStatus;
    });
  });

  protected readonly activeCount = computed(
    () => this.members()?.filter((member) => member.estado).length ?? 0,
  );
  protected readonly inactiveCount = computed(
    () => this.members()?.filter((member) => !member.estado).length ?? 0,
  );
  protected readonly memberTableRows = computed<DataTableRow[]>(() =>
    this.filteredMembers().map((member) => ({
      id: member.id,
      label: this.getMemberName(member),
      values: {
        nombre: this.getMemberName(member),
        codigoSocio: member.codigoSocio,
        fechaIngreso: this.formatMemberDate(member.fechaIngreso),
        membresia: `${member.membresia.estado} · ${this.formatMemberDate(member.membresia.fechaInicio)} - ${this.formatMemberDate(member.membresia.fechaFin)}`,
        estadoSocio: member.estado ? 'Activo' : 'Inactivo',
      },
    })),
  );
  protected readonly memberModalTitle = computed(() => {
    switch (this.memberModalMode()) {
      case 'view':
        return 'Detalle del miembro';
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

  protected closeMemberModal(): void {
    this.memberModalMode.set(null);
    this.selectedMember.set(null);
    this.requestedMemberId.set(null);
    this.memberActionError.set(false);
    this.submittingMember.set(false);
    this.loadingMemberDetails.set(false);
  }

  protected handleMemberAction(event: DataTableActionEvent): void {
    if (event.action === 'edit') {
      return;
    }

    const member = this.members()?.find((current) => current.id === event.rowId);
    if (!member) {
      return;
    }

    this.memberActionError.set(false);
    this.memberModalMode.set(event.action);
    if (event.action === 'view') {
      this.selectedMember.set(null);
      this.requestedMemberId.set(member.id);
      this.loadingMemberDetails.set(true);
      this.membersService.getMember(member.id).subscribe({
        next: (details) => {
          if (this.requestedMemberId() === member.id) {
            this.selectedMember.set(details);
            this.loadingMemberDetails.set(false);
          }
        },
        error: () => {
          if (this.requestedMemberId() === member.id) {
            this.loadingMemberDetails.set(false);
            this.memberActionError.set(true);
          }
        },
      });
      return;
    }

    this.requestedMemberId.set(null);
    this.selectedMember.set(member);
  }

  protected formatMemberDate(value: string): string {
    const [year, month, day] = value.slice(0, 10).split('-').map(Number);
    return new Intl.DateTimeFormat('es-ES', { dateStyle: 'medium' }).format(
      new Date(year, month - 1, day),
    );
  }

  private getMemberName(member: Member): string {
    return `${member.persona.nombres} ${member.persona.apellidos}`.trim();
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
