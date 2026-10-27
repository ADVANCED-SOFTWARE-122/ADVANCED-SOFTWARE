using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.Infrastructure.Identity;

public static class IdentityServiceExtensions
{
    public static IServiceCollection AddIdentityServices(
        this IServiceCollection services)
    {
        services
            .AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 8;
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<QaryatiDbContext>();

        return services;
    }
}
