using Atm.Application.Abstractions.Persistence;
using Atm.Application.Abstractions.Persistence.Repositories;
using Atm.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Atm.Infrastructure.Persistence;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructurePersistence(this IServiceCollection collection)
    {
        collection.AddScoped<IPersistenceContext, PersistenceContext>();

        collection.AddSingleton<IAccountRepository, AccountRepository>();
        collection.AddSingleton<ISessionRepository, SessionRepository>();
        collection.AddSingleton<IOperationHistoryRepository, OperationHistoryRepository>();

        return collection;
    }
}
