using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Funds.Commands.CreateFundCategory;

public sealed record CreateFundCategoryCommand(CreateFundCategoryBody Body) : IRequest<ApiResponse>;
