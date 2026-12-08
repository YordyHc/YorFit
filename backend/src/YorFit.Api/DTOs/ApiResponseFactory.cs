using YorFit.Application.Utilities;

namespace YorFit.Api.DTOs;

public static class ApiResponseFactory
{
    public static ApiResponse<IReadOnlyList<T>> Paged<T>(
        PagedResult<T> result,
        int page,
        int pageSize) =>
        new(
            true,
            result.Items,
            new PaginationMetadata(
                page,
                pageSize,
                result.TotalCount,
                (int)Math.Ceiling(result.TotalCount / (double)pageSize)));
}
