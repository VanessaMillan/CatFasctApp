using CatFactsApp.Gif.Data;
using CatFactsApp.Gif.Repository;
using CatFactsApp.Gif.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CatFactsApp.Gif.Configuration
{
    public static class GifConfiguration
    {
        public static IServiceCollection AddGifConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            services.AddDbContext<GifDbContext>(options =>
            {
                options.UseSqlServer(connectionString);
            }, ServiceLifetime.Transient);

            services.AddTransient<IGifService, GifService>();
            services.AddTransient<IGifRepository, GifRepository>();
            services.AddTransient<IHistoryRepository, HistoryRepository>();
            services.AddTransient<IHistoryService, HistoryService>();
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<GifService>());

            return services;
        }
    }
}
