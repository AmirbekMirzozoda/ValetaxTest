using Application.ExceptionJournals;
using AutoMapper;
using Domain.Entities;

namespace Application.Common.Mappings;

public class ExceptionJournalProfile : Profile
{
    public ExceptionJournalProfile()
    {
        CreateMap<ExceptionJournal, ExceptionJournalDto>();
    }
}