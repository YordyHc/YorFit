import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiClientService } from './api-client.service';

export interface Member {
  id: string;
  codigoSocio: string;
  fechaIngreso: string;
  estado: boolean;
  persona: {
    nombres: string;
    apellidos: string;
    fechaNacimiento: string;
  };
  membresia: {
    fechaInicio: string;
    fechaFin: string;
    estado: string;
  };
}

export interface MemberDetail {
  id: string;
  idPersona: string;
  codigoSocio: string;
  fechaIngreso: string;
  estado: boolean;
}

@Injectable({ providedIn: 'root' })
export class AdminMembersService {
  private readonly api = inject(ApiClientService);

  getMembers(): Observable<Member[]> {
    return this.api.get<Member[]>('socios/listado');
  }

  getMember(id: string): Observable<MemberDetail> {
    return this.api.get<MemberDetail>(`socios/${id}`);
  }

  deleteMember(id: string): Observable<void> {
    return this.api.delete<void>(`socios/${id}`);
  }
}
