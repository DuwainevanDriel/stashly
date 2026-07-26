using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Stashly.Core.Services;
using Stashly.Infrastructure.Data;
using Stashly.Infrastructure.Identity;
using Stashly.Infrastructure.Services;

namespace Stashly.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default") ?? "Data Source=stashly.db";
        services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

        services.AddIdentityCore<AppUser>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireDigit = false;
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<AppDbContext>();

        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IDataSeeder, DataSeeder>();

        services.AddScoped<IRecurringMaterializationService, RecurringMaterializationService>();
        services.AddScoped<IMonthAggregationService, MonthAggregationService>();
        services.AddScoped<IInvestmentService, InvestmentService>();
        services.AddScoped<IBudgetProgressService, BudgetProgressService>();

        return services;
    }
}
