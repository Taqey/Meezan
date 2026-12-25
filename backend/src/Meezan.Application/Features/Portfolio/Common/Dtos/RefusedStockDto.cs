using Meezan.Domain.Services.Stocks;

namespace Meezan.Application.Features.Portfolio.Common.Dtos;

public sealed record RefusedStockDto(string Ticker, string Name, StockRefusal Reason);
