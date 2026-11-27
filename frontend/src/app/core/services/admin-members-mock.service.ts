import { Injectable } from '@angular/core';
import { Observable, of } from 'rxjs';
import { delay } from 'rxjs/operators';

export interface AdminMember {
  id: string;
  initials: string;
  name: string;
  email: string;
  memberCode: string;
  joinedAt: string;
  active: boolean;
}

@Injectable({ providedIn: 'root' })
export class AdminMembersMockService {
  getMembers(): Observable<AdminMember[]> {
    return of([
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
    ]).pipe(delay(350));
  }
}
