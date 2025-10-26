using Domain.Repositories;
using Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static void AddInfrastructureLayer(this IServiceCollection services)
    {
        services.AddMediatR(x => x.RegisterServicesFromAssemblies(typeof(DependencyInjection).Assembly));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ITreeRepository, TreeRepository>();
        services.AddScoped<INodeRepository, NodeRepository>();
        services.AddScoped<IExceptionJournalRepository, ExceptionJournalRepository>();
    }
}