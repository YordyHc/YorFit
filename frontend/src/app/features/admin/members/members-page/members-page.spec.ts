import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideTanStackQuery, QueryClient } from '@tanstack/angular-query-experimental';
import { of } from 'rxjs';

import type { Member } from '../models/member.interface';
import { MembersService } from '../services/members.service';
import { MembersPage } from './members-page';

const members: Member[] = [
  {
    id: '1',
    codigoSocio: 'SOC-001',
    fechaIngreso: '2026-12-05T20:35:05-05:00',
    estado: true,
    persona: {
      nombres: 'Juan Carlos',
      apellidos: 'Pérez López',
      fechaNacimiento: '1995-04-18',
    },
    membresia: {
      fechaInicio: '2026-12-05',
      fechaFin: '2027-01-04',
      estado: 'ACTIVA',
    },
  },
  {
    id: '2',
    codigoSocio: 'SOC-002',
    fechaIngreso: '2026-12-06T09:15:00-05:00',
    estado: false,
    persona: {
      nombres: 'Ana Lucía',
      apellidos: 'Castillo Mendoza',
      fechaNacimiento: '2000-11-09',
    },
    membresia: {
      fechaInicio: '2026-12-06',
      fechaFin: '2027-01-05',
      estado: 'VENCIDA',
    },
  },
];

describe('MembersPage', () => {
  let component: MembersPage;
  let fixture: ComponentFixture<MembersPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MembersPage],
      providers: [
        provideTanStackQuery(
          new QueryClient({
            defaultOptions: { queries: { retry: false } },
          }),
        ),
        {
          provide: MembersService,
          useValue: { getAll: () => of(members) },
        },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(MembersPage);
    component = fixture.componentInstance;
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('resets to the first page when the search changes', () => {
    component.onPaginationChange({ pageIndex: 2, pageSize: 10 });

    const searchInput = fixture.nativeElement.querySelector<HTMLInputElement>('input')!;
    searchInput.value = 'SOC-001';
    searchInput.dispatchEvent(new Event('input'));
    fixture.detectChanges();

    expect(component.pagination()).toEqual({ pageIndex: 0, pageSize: 10 });
    expect(component.paginatedMembers().data).toEqual([members[0]]);
  });
});
