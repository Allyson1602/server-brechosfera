using Brechosfera.Application.Common;
using Brechosfera.Application.Requests.Queries;
using Brechosfera.Domain.Entities;
using Brechosfera.Domain.Repositories;
using Brechosfera.Domain.Repositories.Queries;
using Brechosfera.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Brechosfera.Infrastructure.Repositories;

public class StoreRepository : Repository<Store>, IStoreRepository
{
    public StoreRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Store>> ListByOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken)
    {
        return await DbSet
            .Where(x => x.OwnerUserId == ownerUserId)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? ignoreStoreId = null, CancellationToken cancellationToken = default)
    {
        return await DbSet.AnyAsync(x => x.Name == name && x.Id != ignoreStoreId, cancellationToken);
    }

    public async Task<Store?> GetStoreByIdAsync (Guid id, CancellationToken cancellationToken)
    {
        return await DbSet
            .Include(x => x.Address)
            .Include(x => x.ProductTypes)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<StoreSearchResult> SearchAsync(StoreFilter filter, CancellationToken cancellationToken)
    {
        var stores = DbSet.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim();

            stores = stores.Where(x =>
                x.Name.Contains(search) ||
                (x.Description != null && x.Description.Contains(search)));
        }

        if (filter.LocalType.HasValue)
            stores = stores.Where(x => x.LocalType == filter.LocalType);

        if (filter.MinAveragePrice.HasValue)
            stores = stores.Where(x =>
                x.AveragePrice >= filter.MinAveragePrice.Value);

        if (filter.MaxAveragePrice.HasValue)
            stores = stores.Where(x =>
                x.AveragePrice <= filter.MaxAveragePrice.Value);

        if (!string.IsNullOrWhiteSpace(filter.City))
        {
            var city = filter.City.Trim();

            stores = stores.Where(x =>
                x.Address != null &&
                x.Address.City == city);
        }

        if (!string.IsNullOrWhiteSpace(filter.State))
        {
            var state = filter.State.Trim();

            stores = stores.Where(x =>
                x.Address != null &&
                x.Address.StateCode == state);
        }

        var totalItems = await stores.CountAsync(cancellationToken);

        var items = await stores
            .OrderBy(x => x.Name)
            .ThenBy(x => x.CreatedAt)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new StoreSearchResult(items, totalItems);
    }
}
