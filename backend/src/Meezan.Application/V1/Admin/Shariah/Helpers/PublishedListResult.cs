using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Shariah.Helpers;

public sealed record PublishedListResult(ImportOpinionsDto Result, IReadOnlyList<string> Touched);
