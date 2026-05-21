using CleanArchitecture.Customers;
using CleanArchitecture.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArchitecture.IoC
{
    public static class DependencyContainer
    {
        public static IServiceCollection AddApplicationDependencies(this IServiceCollection services)
        {
            services.AddRepositoryDependencies();
            services.AddCustomersUsesCases();
            return services;
        }
    }
}
