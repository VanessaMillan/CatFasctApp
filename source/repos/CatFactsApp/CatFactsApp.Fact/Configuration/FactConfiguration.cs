using CatFactsApp.Fact.Repository;
using CatFactsApp.Fact.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CatFactsApp.Fact.Configuration
{
    public static class FactConfiguration
    {
        public static IServiceCollection AddFactConfiguration(this IServiceCollection services)
        {
            services.AddTransient<IFactService, FactService>();
            services.AddTransient<ICatFactRepository, CatFactRepository>();
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<FactService>());


            return services;
        }
    }
}
