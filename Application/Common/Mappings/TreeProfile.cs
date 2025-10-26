using Application.Nodes;
using Application.Trees;
using AutoMapper;
using Domain.Entities;

namespace Application.Common.Mappings;

public class TreeProfile : Profile
{
    public TreeProfile()
    {
        CreateMap<Node, NodeDto>()
            .ForMember(dest => dest.Children, opt => opt.MapFrom(src => src.Children));

        CreateMap<Tree, TreeDto>()
            .ForMember(dest => dest.Nodes, opt => opt.MapFrom(src => src.Nodes));
    }
}