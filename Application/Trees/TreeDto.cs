using Application.Nodes;

namespace Application.Trees;

public class TreeDto
{
    public long Id { get; set; }
    public string Name { get; set; } = null!;
    public DateTime CreatedAt { get; set; }

    public List<NodeDto> Nodes { get; set; } = [];
}