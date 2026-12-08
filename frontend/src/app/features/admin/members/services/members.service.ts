import { Injectable, inject } from '@angular/core';
import { lastValueFrom } from 'rxjs';

import { ApiService } from '../../../../core/services/api.service';

import { Member } from '../models/member.interface';
import { MemberRequest } from '../models/member-request.model';

import { ApiResponse } from '../../../../shared/models/api-response.interface';

@Injectable({
  providedIn: 'root',
})
export class MembersService {
  private api = inject(ApiService);

  // GET: Listar socios
  getMembers(): Promise<ApiResponse<Member[]>> {
    return lastValueFrom(this.api.get<ApiResponse<Member[]>>('members'));
  }

  // GET: Obtener socio por ID
  getMember(id: string): Promise<ApiResponse<Member>> {
    return lastValueFrom(this.api.get<ApiResponse<Member>>(`members/${id}`));
  }

  // POST: Registrar socio
  createMember(data: MemberRequest): Promise<ApiResponse<Member>> {
    return lastValueFrom(this.api.post<ApiResponse<Member>>('members', data));
  }

  // PUT: Actualizar socio
  updateMember(id: string, data: MemberRequest): Promise<ApiResponse<Member>> {
    return lastValueFrom(this.api.put<ApiResponse<Member>>(`members/${id}`, data));
  }

  // DELETE: Eliminar socio
  deleteMember(id: string): Promise<ApiResponse<unknown>> {
    return lastValueFrom(this.api.delete<ApiResponse<unknown>>(`members/${id}`));
  }
}
