using Brechosfera.Domain.Entities;

namespace Brechosfera.Domain.Repositories.Queries;

public sealed record StoreSearchResult(
    IReadOnlyList<Store> Items,
    int TotalItems
);
