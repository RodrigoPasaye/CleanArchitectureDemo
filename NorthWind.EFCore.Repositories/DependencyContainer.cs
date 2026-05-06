using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NorthWind.EFCore.Repositories.DataContexts;
using NorthWind.EFCore.Repositories.Repositories;
using NorthWind.Sales.BusinessObjects.Interfaces.Repositories;

namespace NorthWind.EFCore.Repositories {
    public static class DependencyContainer {
        public static IServiceCollection AddRepositories(this IServiceCollection services, IConfiguration configuration, string connectionStringName) {
            services.AddDbContext<NorthWindSalesContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString(connectionStringName)));

            services.AddScoped<INorthWindSalesCommandsRepository, NorthWindSalesCommandsRepository>();

            return services;
        }
    }
}
