using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class ExceptionJournalRepository(AppDbContext context) : BaseRepository<ExceptionJournal>(context), IExceptionJournalRepository;