
using Brechosfera.Domain.Enums;

namespace Brechosfera.Application.Responses;

public sealed record StoreSummaryResponse(
    Guid Id,
    string Name,
    IReadOnlyCollection<StoreReviewResponse> reviews,
    ELocalType LocalType);
