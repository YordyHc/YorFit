import { Injectable } from '@angular/core';
import { Observable, of, throwError } from 'rxjs';
import { delay, map } from 'rxjs/operators';

export interface AdminMember {
  id: string;
  initials: string;
  name: string;
  email: string;
  memberCode: string;
  joinedAt: string;
  active: boolean;
}

export interface NewAdminMember {
  name: string;
  email: string;
}

@Injectable({ providedIn: 'root' })
export class AdminMembersMockService {
  private nextMemberId = 8;
  private members: AdminMember[] = [
    {
      id: 'member-001',
      initials: 'MG',
      name: 'María García',
      email: 'maria.garcia@example.com',
      memberCode: 'YF-2026-001',
      joinedAt: '12/01/2026',
      active: true,
    },
    {
      id: 'member-002',
      initials: 'JR',
      name: 'Javier Ruiz',
      email: 'javier.ruiz@example.com',
      memberCode: 'YF-2026-002',
      joinedAt: '18/02/2026',
      active: true,
    },
    {
      id: 'member-003',
      initials: 'AL',
      name: 'Andrea López',
      email: 'andrea.lopez@example.com',
      memberCode: 'YF-2026-003',
      joinedAt: '03/03/2026',
      active: true,
    },
    {
      id: 'member-004',
      initials: 'CM',
      name: 'Carlos Méndez',
      email: 'carlos.mendez@example.com',
      memberCode: 'YF-2025-084',
      joinedAt: '22/08/2025',
      active: false,
    },
    {
      id: 'member-005',
      initials: 'SV',
      name: 'Sofía Vargas',
      email: 'sofia.vargas@example.com',
      memberCode: 'YF-2026-005',
      joinedAt: '09/04/2026',
      active: true,
    },
    {
      id: 'member-006',
      initials: 'DP',
      name: 'Diego Pérez',
      email: 'diego.perez@example.com',
      memberCode: 'YF-2025-061',
      joinedAt: '14/06/2025',
      active: false,
    },
    {
      id: 'member-007',
      initials: 'RT',
      name: 'Rosa Torres',
      email: 'rosa.torres@example.com',
      memberCode: 'YF-2026-007',
      joinedAt: '27/05/2026',
      active: true,
    },
  ];

  getMembers(): Observable<AdminMember[]> {
    return of(null).pipe(
      delay(350),
      map(() => this.members.map((member) => ({ ...member }))),
    );
  }

  addMember(input: NewAdminMember): Observable<AdminMember> {
    const name = input.name.trim();
    const email = input.email.trim();
    const now = new Date();
    const year = now.getFullYear();
    const latestCode = this.members.reduce((latest, member) => {
      const match = new RegExp(`^YF-${year}-(\\d+)$`).exec(member.memberCode);
      return match ? Math.max(latest, Number(match[1])) : latest;
    }, 0);
    const initials = name
      .split(/\s+/)
      .slice(0, 2)
      .map((part) => part.charAt(0).toLocaleUpperCase())
      .join('');
    const member: AdminMember = {
      id: `member-${String(this.nextMemberId++).padStart(3, '0')}`,
      initials,
      name,
      email,
      memberCode: `YF-${year}-${String(latestCode + 1).padStart(3, '0')}`,
      joinedAt: new Intl.DateTimeFormat('es-ES', {
        day: '2-digit',
        month: '2-digit',
        year: 'numeric',
      }).format(now),
      active: true,
    };

    this.members = [member, ...this.members];
    return of({ ...member }).pipe(delay(350));
  }

  updateMember(id: string, input: NewAdminMember): Observable<AdminMember> {
    const member = this.members.find((current) => current.id === id);
    if (!member) {
      return throwError(() => new Error(`Member ${id} was not found.`));
    }

    const name = input.name.trim();
    const updatedMember: AdminMember = {
      ...member,
      initials: name
        .split(/\s+/)
        .slice(0, 2)
        .map((part) => part.charAt(0).toLocaleUpperCase())
        .join(''),
      name,
      email: input.email.trim(),
    };

    this.members = this.members.map((current) =>
      current.id === id ? updatedMember : current,
    );
    return of({ ...updatedMember }).pipe(delay(350));
  }

  deleteMember(id: string): Observable<void> {
    const memberCount = this.members.length;
    this.members = this.members.filter((member) => member.id !== id);
    if (this.members.length === memberCount) {
      return throwError(() => new Error(`Member ${id} was not found.`));
    }

    return of(undefined).pipe(delay(350));
  }
}
