import { Injectable } from '@angular/core';
import { Observable, of } from 'rxjs';
import { delay } from 'rxjs/operators';

interface AttendanceDay {
  label: string;
  value: number;
}

interface RecentActivity {
  id: number;
  initials: string;
  member: string;
  description: string;
  time: string;
}

export interface AdminDashboardData {
  activeMembers: number;
  memberGrowth: number;
  monthlyRevenue: number;
  revenueGrowth: number;
  expiringMemberships: number;
  todayAttendance: number;
  attendanceChange: number;
  attendanceScale: number;
  weeklyAttendance: AttendanceDay[];
  recentActivity: RecentActivity[];
}

@Injectable({ providedIn: 'root' })
export class AdminDashboardMockService {
  getDashboard(): Observable<AdminDashboardData> {
    return of({
      activeMembers: 1248,
      memberGrowth: 8.2,
      monthlyRevenue: 28450,
      revenueGrowth: 5.4,
      expiringMemberships: 18,
      todayAttendance: 86,
      attendanceChange: 3.1,
      attendanceScale: 140,
      weeklyAttendance: [
        { label: 'Lun', value: 98 },
        { label: 'Mar', value: 122 },
        { label: 'Mié', value: 106 },
        { label: 'Jue', value: 133 },
        { label: 'Vie', value: 116 },
        { label: 'Sáb', value: 74 },
        { label: 'Dom', value: 52 },
      ],
      recentActivity: [
        {
          id: 1,
          initials: 'MG',
          member: 'María García',
          description: 'Renovó su membresía mensual',
          time: 'hace 12 min',
        },
        {
          id: 2,
          initials: 'JR',
          member: 'Javier Ruiz',
          description: 'Nuevo miembro registrado',
          time: 'hace 38 min',
        },
        {
          id: 3,
          initials: 'AL',
          member: 'Andrea López',
          description: 'Asistencia registrada',
          time: 'hace 1 h',
        },
        {
          id: 4,
          initials: 'CM',
          member: 'Carlos Méndez',
          description: 'Renovó su membresía trimestral',
          time: 'hace 2 h',
        },
      ],
    }).pipe(delay(450));
  }
}
