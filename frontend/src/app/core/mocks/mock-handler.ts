import { HttpRequest, HttpResponse } from '@angular/common/http';

import { Observable, of } from 'rxjs';

import { MEMBERS_MOCK } from './members.mock';

export function handleMockRequest(
  req: HttpRequest<unknown>,
): Observable<HttpResponse<unknown>> | null {
  const url = new URL(req.urlWithParams, 'http://localhost');

  if (req.method !== 'GET' || url.pathname !== '/api/socios/listado') {
    return null;
  }

  const page = Number(url.searchParams.get('pagina') ?? 1);
  const pageSize = Number(url.searchParams.get('tamanoPagina') ?? 50);
  const totalCount = MEMBERS_MOCK.length;
  const startIndex = (page - 1) * pageSize;

  return of(
    new HttpResponse({
      status: 200,
      body: {
        success: true,
        data: MEMBERS_MOCK.slice(startIndex, startIndex + pageSize),
        pagination: {
          page,
          pageSize,
          totalCount,
          totalPages: Math.ceil(totalCount / pageSize),
        },
      },
    }),
  );
}
