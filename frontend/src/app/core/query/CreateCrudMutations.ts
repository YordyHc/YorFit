import { inject } from '@angular/core';
import { injectMutation, QueryClient } from '@tanstack/angular-query';
import { firstValueFrom, Observable } from 'rxjs';

import { createQueryKeys } from './CreateQueryKeys';

export function createCrudMutations<T, CreateDto, UpdateDto>(
  keys: ReturnType<typeof createQueryKeys>,
  api: {
    create: (dto: CreateDto) => Observable<T>;
    update: (id: number | string, dto: UpdateDto) => Observable<T>;
    delete: (id: number | string) => Observable<void>;
  },
) {
  const client = inject(QueryClient);

  const create = injectMutation(() => ({
    mutationFn: (dto: CreateDto) => firstValueFrom(api.create(dto)),

    onSuccess: () =>
      client.invalidateQueries({
        queryKey: keys.all,
      }),
  }));

  const update = injectMutation(() => ({
    mutationFn: ({ id, dto }: { id: number | string; dto: UpdateDto }) =>
      firstValueFrom(api.update(id, dto)),

    onSuccess: (_, variables) => {
      client.invalidateQueries({
        queryKey: keys.all,
      });

      client.invalidateQueries({
        queryKey: keys.detail(variables.id),
      });
    },
  }));

  const remove = injectMutation(() => ({
    mutationFn: (id: number | string) => firstValueFrom(api.delete(id)),

    onSuccess: () =>
      client.invalidateQueries({
        queryKey: keys.all,
      }),
  }));

  return {
    create,
    update,
    remove,
  };
}
