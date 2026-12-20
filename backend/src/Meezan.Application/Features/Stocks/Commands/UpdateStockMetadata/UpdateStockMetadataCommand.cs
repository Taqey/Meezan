using MediatR;
using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Stocks.Commands.UpdateStockMetadata;

public sealed record UpdateStockMetadataCommand(int StockId, UpdateStockMetadataDto Request)
    : IRequest<ApiResponse<UpdatedStockMetadataResult>>;
