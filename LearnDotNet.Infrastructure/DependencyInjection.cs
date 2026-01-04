using LearnDotNet.Application.Interfaces;
using LearnDotNet.Infrastructure.Persistence;
using LearnDotNet.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LearnDotNet.Infrastructure
{
    public static class DependencyInjection
    {
        public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions();
            services.AddDatabase(configuration);

            services.AddMemoryCache();

            services.AddScoped<IBookService, BookService>();
            services.AddScoped<IAuthorService, AuthorService>();
        }

        public static void AddDatabase(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<LearnDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("Learn"));
            });

            services.AddScoped<ILearnDbContext>(provider => provider.GetService<LearnDbContext>());
        }
    }
}
