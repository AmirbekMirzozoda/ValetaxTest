using Domain.Common.AbstractClasses;

namespace Domain.Entities;

public class Node : EntityBase
{
    public long TreeId { get; set; }
    public long? ParentId { get; set; }
    public string Name { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Level { get; set; }

    public Tree? Tree { get; set; }
    public Node? Parent { get; set; }
    public List<Node>? Children { get; set; } = [];
}