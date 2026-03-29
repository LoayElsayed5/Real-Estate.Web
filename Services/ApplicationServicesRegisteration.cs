using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Services.Attachment;
using Services.IdentityServices;
using Services.PropertyServices;
using Services.WishListServices;
using ServicesAbstracion;
using ServicesAbstracion.Attachment;
using ServicesAbstracion.IdentityAbstracions;
using ServicesAbstracion.PropertyAbstractions;
using ServicesAbstracion.WishListAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public static class ApplicationServicesRegisteration
    {
        public static IServiceCollection ApplicationServices(this IServiceCollection Services)
        {
            Services.AddScoped<IAttachmentService>(sp =>
            {
                var env = sp.GetRequiredService<IWebHostEnvironment>();
                return new AttachmentService(env.WebRootPath);
            });


            Services.AddScoped<IServiceManger, ServiceManger>();

            Services.AddScoped<IPropertyService, PropertyService>();
            Services.AddScoped<Func<IPropertyService>>(Provider =>
            () => Provider.GetRequiredService<IPropertyService>());



            Services.AddScoped<IAuthenticationService, AuthenticationService>();
            Services.AddScoped<Func<IAuthenticationService>>(Provider =>
            () => Provider.GetRequiredService<IAuthenticationService>());

            Services.AddScoped<ISuperAdminService, SuperAdminService>();
            Services.AddScoped<Func<ISuperAdminService>>(Provider =>
            () => Provider.GetRequiredService<ISuperAdminService>());


            //Services.AddScoped<IWishListService, WishListService>();
            //Services.AddScoped<Func<IWishListService>>(Provider =>
            //() => Provider.GetRequiredService<IWishListService>());


            //builder.Services.AddAutoMapper(typeof(AssemblyReference).Assembly);
            Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
            return Services;
        }
    }
}
