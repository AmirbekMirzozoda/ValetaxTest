using MediatR;

namespace Application.Nodes.NodeRename;

public record NodeRenameCommand(long NodeId, string NewNodeName) : IRequest;
