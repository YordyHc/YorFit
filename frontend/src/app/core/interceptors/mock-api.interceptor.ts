import { HttpInterceptorFn } from '@angular/common/http';

import { environment } from '../../../environments/environment';

import { handleMockRequest } from '../mocks/mock-handler';

import { of } from 'rxjs';

export const mockApiInterceptor: HttpInterceptorFn = (req, next) => {
  // Si los mocks están desactivados,
  // continuar hacia el backend real.

  if (!environment.useMocks) {
    return next(req);
  }

  // Procesar la petición ficticia.

  const mockResponse = handleMockRequest(req);

  // Si existe una respuesta ficticia,
  // devolverla sin llegar al backend.

  if (mockResponse) {
    return mockResponse;
  }

  // Si no existe un mock para ese endpoint,
  // continuar con la petición normal.

  return next(req);
};
