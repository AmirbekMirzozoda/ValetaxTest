using Domain.Common.AbstractClasses;

namespace Domain.Entities;

public class ExceptionJournal : EntityBase
{
    public long EventId { get; set; }
    public string Type { get; set; }
    public string? Message { get; set; }
    public string? StackTrace { get; set; }
    public string? RequestPath { get; set; }
    public string? QueryParams { get; set; }
    public string? BodyParams { get; set; }
    public int ResponseStatus { get; set; }
    public DateTime CreatedAt { get; set; }
}