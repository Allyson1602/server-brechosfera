
using Brechosfera.Domain.Enums;

namespace Brechosfera.Application.Requests.Queries;

public sealed record StoreListQuery(
    string? Search,
    ELocalType? LocalType,
    decimal? MinAveragePrice,
    decimal? MaxAveragePrice,
    string? City,
    string? State,
    int Page = 1,
    int PageSize = 20);
