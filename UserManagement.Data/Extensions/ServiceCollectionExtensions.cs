using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using UserManagement.Data;

namespace Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services, IConfiguration configuration)
    {
        // Development-only switch: allows running against InMemory instead of a real SQL Server instance.
        var useInMemoryDatabase = configuration.GetValue<bool>("UseInMemoryDatabase");

        services.AddDbContext<DataContext>(options =>
        {
            if (useInMemoryDatabase)
            {
                options.UseInMemoryDatabase("UserManagement.Data.DataContext");
            }
            else
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            }
        });

        return services.AddScoped<IDataContext>(sp => sp.GetRequiredService<DataContext>());
    }
}
