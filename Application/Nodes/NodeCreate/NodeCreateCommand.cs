using MediatR;

namespace Application.Nodes.NodeCreate;

public record NodeCreateCommand(string TreeName, long? ParentNodeId, string NodeName) : IRequest;
