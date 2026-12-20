using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Entities;

namespace Meezan.Application.Features.Funds.Classification.Queries.GetClassificationBackup;

public sealed record GetClassificationBackupQuery : IRequest<ApiResponse<List<FundClassificationBackup>>>;
