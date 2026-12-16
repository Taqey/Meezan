using MediatR;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.Shariah;
using Meezan.Application.Common.Interfaces.Repositories.Stocks;
using Meezan.Application.Common.Results;
using Meezan.Domain.Entities;
using Meezan.Domain.Enums;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Meezan.Application.Features.Shariah.Commands.ImportFaisalOsoulOpinions;

/// <summary>
/// Manual, re-runnable import of the two manually-published boards (Faisal Bank, Osoul)
/// from <c>shariah_opinions_faisal_osoul.json</c> — their published PDF reports are the
/// source of truth, the scraper no longer writes these two SourceKeys.
///
/// <para>
/// Universal three-state rule, per (stock, board) pair, for all 7 boards:
/// board explicitly lists the stock as compliant → <c>"compliant"</c>;
/// board explicitly lists it as non-compliant → <c>"non_compliant"</c>;
/// stock not covered by that board at all → no row at all (status null = "لا يوجد رأي").
/// A missing opinion is never defaulted to compliant and never to non-compliant.
/// </para>
///
/// <para>
/// Each run REPLACES that source's full opinion set (never additive): rows for tickers the
/// file no longer lists — including stale scraper values — are deleted, so those pairs
/// resolve to "no opinion". Tickers listed in a source's <c>has_shariah_board</c> get no
/// opinion row for that source: they follow the existing HasShariahBoard convention
/// (excluded from that source's opinion/ratio evaluation) and the persisted
/// ShariahCompliance.HasShariahBoard flag is not touched here.
/// </para>
/// </summary>
public record ImportFaisalOsoulOpinionsCommand(string? JsonPath = null)
    : IRequest<Result<ImportFaisalOsoulOpinionsResult>>;
