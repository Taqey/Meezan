namespace Meezan.Application.Common.Models.Dto;

public sealed class PaginationDto<T>
{
    public int TotalPages { get; set; }
    public int TotalItems { get; set; }
    public List<T> Items { get; set; } = new();
}
