namespace Domain.Common.Models;

public class PagingModel<TDto>
{
    public int Skip { get; set; }
    public int Take { get; set; }
    public int TotalItems { get; set; }
    public List<TDto> Items { get; set; } = [];
}