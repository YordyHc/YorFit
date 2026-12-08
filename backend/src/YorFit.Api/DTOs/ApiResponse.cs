using System.Text.Json.Serialization;

namespace YorFit.Api.DTOs;

/// <summary>Standard envelope returned by the API.</summary>
public sealed record ApiResponse<T>(
    bool Success,
    T? Data,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    PaginationMetadata? Pagination = null);

/// <summary>Pagination metadata for a response containing a page of results.</summary>
public sealed record PaginationMetadata(
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);
