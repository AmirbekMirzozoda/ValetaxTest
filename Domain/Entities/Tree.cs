using Domain.Common.AbstractClasses;

namespace Domain.Entities;

public class Tree : EntityBase
{
    public string Name { get; set; }
    public DateTime CreatedAt { get; set; }
    
    public List<Node> Nodes { get; set; } = [];
}