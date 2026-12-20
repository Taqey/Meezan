using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Entities;

namespace Meezan.Application.Features.Funds.Types.Queries.GetFundTypeById;

public sealed record GetFundTypeByIdQuery(int Id) : IRequest<ApiResponse<FundTypeDefinition>>;
