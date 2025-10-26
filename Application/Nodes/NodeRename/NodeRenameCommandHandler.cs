using Application.Common.Exceptions;
using Domain.Repositories;
using MediatR;

namespace Application.Nodes.NodeRename;

public class NodeRenameCommandHandler(INodeRepository nodeRepository) : IRequestHandler<NodeRenameCommand>
{
    public async Task Handle(NodeRenameCommand request, CancellationToken cancellationToken)
    {
        var node = await nodeRepository.GetByIdAsync(request.NodeId, cancellationToken);
        if (node is null) throw new NodeNotFoundException("Node not found.");

        var duplicate = await nodeRepository.GetByNameAsync(node.ParentId, request.NewNodeName, cancellationToken);
        if (duplicate?.Id == node.Id) return;
        if (duplicate is not null && duplicate.TreeId == node.TreeId)
            throw new DuplicateNodeNameException("Node name must be unique among siblings.");

        node.Name = request.NewNodeName;

        await nodeRepository.UpdateAndSaveChangesAsync(node, cancellationToken);
    }
}