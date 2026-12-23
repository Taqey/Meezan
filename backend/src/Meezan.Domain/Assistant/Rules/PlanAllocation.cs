using Meezan.Domain.Money;

namespace Meezan.Domain.Assistant.Rules;

public sealed record PlanAllocation(AssetClass Bucket, double Percent);
