using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Entities;

namespace Meezan.Application.Features.Funds.Types.Commands.UpdateFundType;

public sealed record UpdateFundTypeCommand : IRequest<ApiResponse<FundTypeDefinition>>, ITransactionalCommand, IInvalidatesFundCatalog
{
    public int Id { get; init; }
    public string? NameAr { get; init; }
    public string? NameEn { get; init; }
    public string? Icon { get; init; }
    public string? Color { get; init; }
    public int? DisplayOrder { get; init; }
    public bool? IsVisible { get; init; }
}
