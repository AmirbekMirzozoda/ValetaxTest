using MediatR;

namespace Application.Nodes.NodeDelete;

public record NodeDeleteCommand(long NodeId) : IRequest;
