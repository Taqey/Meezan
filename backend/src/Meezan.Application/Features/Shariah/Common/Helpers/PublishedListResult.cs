using Meezan.Application.Features.Shariah.Common.Dtos;

namespace Meezan.Application.Features.Shariah.Common.Helpers;

public sealed record PublishedListResult(ImportOpinionsDto Result, IReadOnlyList<string> Touched);
