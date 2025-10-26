using MediatR;

namespace Application.Trees.TreeGet;

public record TreeGetQuery(string TreeName) : IRequest<TreeDto>;