using Application.Common.Exceptions;
using Domain.Repositories;
using MediatR;

namespace Application.Nodes.NodeDelete;

public class NodeDeleteCommandHandler(INodeRepository nodeRepository) : IRequestHandler<NodeDeleteCommand>
{
    public async Task Handle(NodeDeleteCommand request, CancellationToken cancellationToken)
    {
        var node = await nodeRepository.GetByIdAsync(request.NodeId, cancellationToken);
        if (node is null)
        {
            throw new NodeNotFoundException("Node not found.");
        }

        await nodeRepository.DeleteAndSaveChangesAsync(node, cancellationToken);
    }
}