using Brechosfera.Domain.Enums;

namespace Brechosfera.Domain.Repositories.Queries;

public sealed record StoreFilter(
    string? Search,
    ELocalType? LocalType,
    decimal? MinAveragePrice,
    decimal? MaxAveragePrice,
    string? City,
    string? State,
    int Page,
    int PageSize);
