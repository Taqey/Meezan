using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Funds.Commands.CreateFundCategory;

public sealed record CreateFundCategoryCommand(CreateFundCategoryBody Body) : IRequest<ApiResponse>;
