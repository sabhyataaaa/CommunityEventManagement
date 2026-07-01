using CommunityEventManagement.Data.UnitOfWork;
using CommunityEventManagement.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityEventManagement.Data;

/// <summary>Extension methods for registering the Data layer with Microsoft DI.</summary>
public static class DataServiceExtensions
{
    public static IServiceCollection AddDataLayer(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString)
                   .EnableSensitiveDataLogging(false));

        services.AddScoped<IUnitOfWork, UnitOfWork.UnitOfWork>();
        return services;
    }
}
