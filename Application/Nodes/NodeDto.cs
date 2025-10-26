namespace Application.Nodes;

public class NodeDto
{
    public long Id { get; set; }
    public long TreeId { get; set; }
    public long? ParentId { get; set; }
    public string Name { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Level { get; set; }
    
    public List<NodeDto> Children { get; set; } = [];
}