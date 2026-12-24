using Meezan.Domain.Enums.Funds;

namespace Meezan.Domain.Entities.Funds;

public sealed class FundCategoryAssignment
{
    public int FundId { get; set; }
    public int FundCategoryId { get; set; }
    public AssignmentOrigin Origin { get; set; }
    public string? AssignedBy { get; set; }
    public DateTime AssignedAt { get; set; }
}
