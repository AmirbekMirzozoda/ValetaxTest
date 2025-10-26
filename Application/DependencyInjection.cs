using Application.Common.Mappings;
using Application.ExceptionJournals.ExceptionJournalGetRange;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
    public static void AddApplicationLayer(this IServiceCollection services)
    {
        services.AddMediatR(x => x.RegisterServicesFromAssemblies(typeof(DependencyInjection).Assembly));
        services.AddAutoMapper(_ => { }, typeof(TreeProfile).Assembly);
        
        services.AddScoped<ExceptionJournalSpec>();
    }
}