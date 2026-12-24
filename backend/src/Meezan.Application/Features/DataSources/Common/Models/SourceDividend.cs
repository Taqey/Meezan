namespace Meezan.Application.Features.DataSources.Common.Models;

/// <param name="ExDay">The first day the share trades without the cash: checked on 2026-12-24 against the closes, which fall by the amount on that very day.</param>
public sealed record SourceDividend(decimal Amount, DateOnly ExDay, DateOnly? PaidOn);
