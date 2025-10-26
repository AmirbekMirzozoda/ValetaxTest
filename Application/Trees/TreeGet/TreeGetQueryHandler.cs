using AutoMapper;
using Domain.Entities;
using Domain.Repositories;
using MediatR;

namespace Application.Trees.TreeGet;

public class TreeGetQueryHandler(ITreeRepository treeRepository, IMapper mapper)
    : IRequestHandler<TreeGetQuery, TreeDto>
{
    public async Task<TreeDto> Handle(TreeGetQuery request, CancellationToken cancellationToken)
    {
        var tree = await treeRepository.GetByNameAsync(request.TreeName, cancellationToken);

        if (tree is null)
        {
            tree = new Tree
            {
                Name = request.TreeName
            };

            await treeRepository.AddAndSaveChangesAsync(tree, cancellationToken);
        }

        tree.Nodes = tree.Nodes.FindAll(n => n.ParentId == null);

        return mapper.Map<TreeDto>(tree);
    }
}