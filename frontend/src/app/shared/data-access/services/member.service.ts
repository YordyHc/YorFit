import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BaseApiService } from '../../../core/services/BaseApi.service';

import type {
  Member,
  CreateMemberDto,
  UpdateMemberDto,
} from '../../../features/admin/members/models/member.model';

@Injectable({
  providedIn: 'root',
})
export class MemberService extends BaseApiService<
  Member,
  CreateMemberDto,
  UpdateMemberDto
> {
  constructor(http: HttpClient) {
    super(http, 'users');
  }
}
