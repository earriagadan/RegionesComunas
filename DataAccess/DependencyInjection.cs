using DataAccess.Repositories;
using DataAccess.Sql;
using Microsoft.Extensions.DependencyInjection;

namespace DataAccess;

public static class DependencyInjection
{
    /// <summary>
    /// Registra los repositorios de acceso a datos. Las implementaciones son
    /// internas: el consumidor solo conoce las interfaces y las entidades.
    /// </summary>
    /// <param name="connectionString">
    /// Cadena de conexión del usuario SQL de la aplicación (User Secrets o variables de entorno).
    /// </param>
    public static IServiceCollection AddDataAccess(this IServiceCollection services, string? connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "No se configuró la cadena de conexión 'ConnectionStrings:RegionesComunas'. " +
                "Defínala con User Secrets o con la variable de entorno ConnectionStrings__RegionesComunas.");
        }

        // El ejecutor no guarda estado más allá de la cadena de conexión: una única instancia basta.
        services.AddSingleton(new StoredProcedureExecutor(connectionString));
        services.AddScoped<IRegionRepository, RegionRepository>();
        services.AddScoped<IComunaRepository, ComunaRepository>();

        return services;
    }
}
