import { HttpClient, HttpParams } from '@angular/common/http';

import { Observable } from 'rxjs';
import { API_URL } from '../config/api.config';

export class BaseApiService<T, CreateDto, UpdateDto> {
  protected readonly apiUrl: string;

  constructor(
    protected http: HttpClient,
    protected endpoint: string,
  ) {
    this.apiUrl = `${API_URL}/${endpoint}`;
  }

  getAll(params?: HttpParams): Observable<T[]> {
    return this.http.get<T[]>(this.apiUrl, { params });
  }

  getById(id: number | string): Observable<T> {
    return this.http.get<T>(`${this.apiUrl}/${id}`);
  }

  create(dto: CreateDto): Observable<T> {
    return this.http.post<T>(this.apiUrl, dto);
  }

  update(id: number | string, dto: UpdateDto): Observable<T> {
    return this.http.put<T>(`${this.apiUrl}/${id}`, dto);
  }

  delete(id: number | string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
