import { Injectable, inject } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { lastValueFrom } from 'rxjs';

import { ApiService } from '../../../../core/services/api.service';

import { Member, MemberDetail } from '../models/member.interface';
import { MemberRequest } from '../models/member-request.model';

import { PaginatedApiResponse } from '../../../../shared/models/api-response.interface';

@Injectable({
  providedIn: 'root',
})
export class MembersService {
  private api = inject(ApiService);

  // GET: Listar socios
  getMembers(page: number, pageSize: number): Promise<PaginatedApiResponse<Member[]>> {
    const params = new HttpParams()
      .set('pagina', page)
      .set('tamanoPagina', pageSize);

    return lastValueFrom(
      this.api.get<PaginatedApiResponse<Member[]>>('socios/listado', params),
    );
  }

  // GET: Obtener socio por ID
  getMember(id: string): Promise<MemberDetail> {
    return lastValueFrom(this.api.get<MemberDetail>(`socios/${id}`));
  }

  // POST: Registrar socio
  createMember(data: MemberRequest): Promise<string> {
    return lastValueFrom(this.api.post<string>('socios', data));
  }

  // DELETE: Eliminar socio
  deleteMember(id: string): Promise<void> {
    return lastValueFrom(this.api.delete<void>(`socios/${id}`));
  }
}
