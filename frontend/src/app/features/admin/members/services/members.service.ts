import { inject, Injectable } from '@angular/core';

import { map, Observable } from 'rxjs';

import { ApiClientService } from '../../../../core/http/api-client.service';

import { Member } from '../models/member.interface';

@Injectable({
  providedIn: 'root',
})
export class MembersService {
  private api = inject(ApiClientService);

  private readonly endpoint = 'members.json';

  /**
   * Obtener todos los miembros.
   */
  getAll(): Observable<Member[]> {
    return this.api.get<Member[]>(this.endpoint);
  }

  /**
   * Obtener un miembro por ID.
   */
  getById(id: string): Observable<Member | undefined> {
    return this.getAll().pipe(map((members) => members.find((member) => member.id === id)));
  }
}
