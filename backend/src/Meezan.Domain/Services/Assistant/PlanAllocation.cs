using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.Assistant;

public sealed record PlanAllocation(AssetClass Bucket, double Percent);
