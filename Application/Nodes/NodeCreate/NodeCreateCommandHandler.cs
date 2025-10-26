using Application.Common.Exceptions;
using Domain.Entities;
using Domain.Repositories;
using MediatR;

namespace Application.Nodes.NodeCreate;

public class NodeCreateCommandHandler(ITreeRepository treeRepository, INodeRepository nodeRepository)
    : IRequestHandler<NodeCreateCommand>
{
    public async Task Handle(NodeCreateCommand request, CancellationToken cancellationToken)
    {
        var tree = await treeRepository.GetByNameAsync(request.TreeName, cancellationToken);
        if (tree is null)
        {
            throw new TreeNotFoundException("Tree not found.");
        }

        if (request.ParentNodeId is not null)
        {
            var parent = tree.Nodes.FirstOrDefault(n => n.Id == request.ParentNodeId);
            if (parent is null) throw new NodeNotFoundException("Parent node not found or belongs to another tree.");
        }

        var duplicate = tree.Nodes.FirstOrDefault(n => n.ParentId == request.ParentNodeId && n.Name == request.NodeName);
        if (duplicate is not null)
            throw new DuplicateNodeNameException("Node name must be unique among siblings.");

        var newNode = new Node
        {
            TreeId = tree.Id,
            ParentId = request.ParentNodeId,
            Name = request.NodeName,
            Level = await GetNodeLevel(request.ParentNodeId, tree.Nodes)
        };

        await nodeRepository.AddAndSaveChangesAsync(newNode, cancellationToken);
    }

    private static Task<int> GetNodeLevel(long? parentId, List<Node> treeNodes)
    {
        if (parentId is null) return Task.FromResult(1);

        var parent = treeNodes.FirstOrDefault(n => n.Id == parentId);
        return Task.FromResult(parent is null ? 1 : parent.Level + 1);
    }
}