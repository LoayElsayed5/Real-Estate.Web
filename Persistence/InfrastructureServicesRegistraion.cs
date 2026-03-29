using DomainLayer.Contracts;
using DomainLayer.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Data;
using Persistence.Identity;
using Persistence.Repositories;
using System.Numerics;

namespace Persistence
{
    public static class InfrastructureServicesRegistraion
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection Services, IConfiguration Configuration)
        {


            Services.AddScoped<IUnitOfWork,UnitOfWork>();
            Services.AddScoped<IDataSeeding,DataSeeding>();
            //Services.AddScoped<IWishListRepository,WishListRepository>();


            Services.AddDbContext<StoreIdentityDbContext>(Options =>
            {
                Options.UseSqlServer(Configuration.GetConnectionString("IdentityConnection"));
            });

            Services.AddIdentityCore<ApplicationUser>(Opions =>
            {

            })
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<StoreIdentityDbContext>()
                .AddDefaultTokenProviders(); 
            //Password reset tokens ,  Email confirmation tokens ,  Two - factor tokens



            Services.AddDbContext<StoreDbContext>(Options =>
            {
                Options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection"));
            });




            return Services;
        }
    }

}
