export function createQueryKeys<TEntity extends string>(entidad: TEntity) {
  return {
    all: [entidad] as const,

    lists: () => [entidad, 'list'] as const,

    list: <TFilters>(filters?: TFilters) => [entidad, 'list', filters] as const,

    details: () => [entidad, 'detail'] as const,

    detail: (id: number | string) => [entidad, 'detail', id] as const,
  };
}
