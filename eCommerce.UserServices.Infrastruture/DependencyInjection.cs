using eCommerce.UserServices.Infrastruture.Repositories;
using eCommerce.UserServices.Core.RepositoryContracts;
using Microsoft.Extensions.DependencyInjection;
using eCommerce.UserServices.Infrastruture.Context;
namespace eCommerce.UserServices.Infrastruture
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrasture(this IServiceCollection services) {
            //TODO: Add services later
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<DapperDbContext>();
            return services;
        }
    }
}
