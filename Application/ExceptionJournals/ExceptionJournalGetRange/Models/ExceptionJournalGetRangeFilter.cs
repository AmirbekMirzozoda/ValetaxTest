namespace Application.ExceptionJournals.ExceptionJournalGetRange.Models;

public class ExceptionJournalGetRangeFilter
{
    public string? Type { get; set; }
    public int? ResponseStatus { get; set; }
    public long? EventId { get; set; }
    public string? RequestPath { get; set; }
    public DateTime? FromCreatedAt { get; set; }
    public DateTime? ToCreatedAt { get; set; }
}