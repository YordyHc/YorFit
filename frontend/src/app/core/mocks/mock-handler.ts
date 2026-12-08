import { HttpRequest, HttpResponse } from '@angular/common/http';

import { Observable, of } from 'rxjs';

import { MEMBERS_MOCK } from './members.mock';

export function handleMockRequest(
  req: HttpRequest<unknown>,
): Observable<HttpResponse<unknown>> | null {
  const url = req.url;

  // GET socios
  if (url.endsWith('/api/socios/listado') && req.method === 'GET') {
    return of(
      new HttpResponse({
        status: 200,
        body: MEMBERS_MOCK,
      }),
    );
  }

  // GET usuarios
  if (url.endsWith('/api/members') && req.method === 'GET') {
    return of(
      new HttpResponse({
        status: 200,
        body: MEMBERS_MOCK,
      }),
    );
  }

  // POST usuarios
  if (url.endsWith('/api/usuarios') && req.method === 'POST') {
    return of(
      new HttpResponse({
        status: 201,
        body: {
          success: true,
          message: 'Usuario registrado correctamente',
          data: {
            id: 3,
            ...(req.body as object),
          },
        },
      }),
    );
  }

  return null;
}
