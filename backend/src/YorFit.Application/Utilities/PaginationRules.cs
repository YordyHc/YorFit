using YorFit.Domain.Exceptions;

namespace YorFit.Application.Utilities;

public static class PaginationRules
{
    public const int DefaultPageSize = 50;
    public const int MaximumPageSize = 100;

    public static int GetOffset(int page, int pageSize)
    {
        if (page < 1)
            throw new BusinessRuleException("La página debe ser mayor que cero.");

        if (pageSize < 1 || pageSize > MaximumPageSize)
            throw new BusinessRuleException(
                $"El tamaño de página debe estar entre 1 y {MaximumPageSize}.");

        if (page > int.MaxValue / pageSize)
            throw new BusinessRuleException("La página solicitada está fuera del rango permitido.");

        return (page - 1) * pageSize;
    }
}
