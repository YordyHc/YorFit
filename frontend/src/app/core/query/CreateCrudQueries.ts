import { queryOptions } from '@tanstack/angular-query';
import { Observable, firstValueFrom } from 'rxjs';

import { createQueryKeys } from './CreateQueryKeys';

export function createCrudQueries<T>(
  entidad: string,
  api: {
    getAll: () => Observable<T[]>;
    getById: (id: number | string) => Observable<T>;
  },
) {
  const keys = createQueryKeys(entidad);

  return {
    keys,

    all: () =>
      queryOptions({
        queryKey: keys.all,
        queryFn: () => firstValueFrom(api.getAll()),
      }),

    detail: (id: number | string) =>
      queryOptions({
        queryKey: keys.detail(id),
        queryFn: () => firstValueFrom(api.getById(id)),
      }),
  };
}
