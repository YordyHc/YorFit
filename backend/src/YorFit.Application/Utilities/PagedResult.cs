namespace YorFit.Application.Utilities;

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount);
