import { Injectable, inject } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { lastValueFrom } from 'rxjs';

import { ApiService } from '../../../../core/services/api.service';

import type { MemberDetail, MemberListItem } from '../models/member.interface';
import type { CreateMemberRequest } from '../models/create-member-request.model';

import type {
  ApiResponse,
  PaginatedApiResponse,
} from '../../../../shared/models/api-response.interface';

@Injectable({
  providedIn: 'root',
})
export class MembersService {
  private readonly api = inject(ApiService);

  listMembers(page: number, pageSize: number): Promise<PaginatedApiResponse<MemberListItem[]>> {
    const params = new HttpParams()
      .set('pagina', page)
      .set('tamanoPagina', pageSize);

    return lastValueFrom(
      this.api.get<PaginatedApiResponse<MemberListItem[]>>('socios/listado', params),
    );
  }

  getMemberById(id: string): Promise<ApiResponse<MemberDetail>> {
    return lastValueFrom(this.api.get<ApiResponse<MemberDetail>>(`socios/${id}`));
  }

  createMember(data: CreateMemberRequest): Promise<ApiResponse<string>> {
    return lastValueFrom(this.api.post<ApiResponse<string>>('socios', data));
  }

  deleteMember(id: string): Promise<void> {
    return lastValueFrom(this.api.delete<void>(`socios/${id}`));
  }
}
