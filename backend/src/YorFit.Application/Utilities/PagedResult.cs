namespace YorFit.Application.Utilities;

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount)
{
    public PagedResult<TResult> Map<TResult>(Func<T, TResult> map) =>
        new(Items.Select(map).ToList(), TotalCount);
}
