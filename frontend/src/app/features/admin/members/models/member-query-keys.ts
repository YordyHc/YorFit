export const memberQueryKeys = {
  all: ['members'] as const,

  lists: () => [...memberQueryKeys.all, 'list'] as const,

  details: () => [...memberQueryKeys.all, 'detail'] as const,

  detail: (id: string) => [...memberQueryKeys.details(), id] as const,
};
