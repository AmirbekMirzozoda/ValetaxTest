using Domain.Common.AbstractClasses;

namespace Domain.Entities;

public class User : EntityBase
{
    public string Code { get; set; }
    public DateTime CreatedAt { get; set; }
}