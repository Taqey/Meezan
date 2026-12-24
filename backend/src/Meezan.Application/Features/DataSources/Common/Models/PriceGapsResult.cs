using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.DataSources.Common.Models;

public sealed record PriceGapsResult(IReadOnlyList<PricePoint> Missing, IReadOnlyList<PricePoint> Different);
