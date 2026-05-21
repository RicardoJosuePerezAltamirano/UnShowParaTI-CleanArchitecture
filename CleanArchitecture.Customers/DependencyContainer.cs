using CleanArchitecture.Abstractions.UseCases;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchitecture.Customers
{
    public static class DependencyContainer
    {
        public static IServiceCollection AddCustomersUsesCases(this IServiceCollection services)
        {
            services.AddScoped<IAddCustomerInputPort, AddCustomerInteractor>();
            return services;
        }
    }
}
