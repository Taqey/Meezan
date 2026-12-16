using MediatR;
using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.Shariah;
using Meezan.Application.Common.Interfaces.Repositories.Stocks;
using Meezan.Application.Common.Models.Stocks;
using Meezan.Application.Common.Results;
using Meezan.Domain.Entities;
using Meezan.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Meezan.Application.Features.Shariah.Commands.RefreshShariahData;

public record RefreshShariahDataResult(
    bool Success,
    string? Message,
    int PctUpdatedCount,
    int SkippedNoValueCount,
    int SkippedNotFoundCount,
    int StocksFullyRefreshedCount);
