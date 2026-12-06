import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiClientService } from './api-client.service';

export interface Member {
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
    return this.api.get<Member[]>('socios/filtrado');
  }

  getMember(id: string): Observable<Member> {
    return this.api.get<Member>(`socios/${id}`);
  }

  deleteMember(id: string): Observable<void> {
    return this.api.delete<void>(`socios/${id}`);
  }
}
