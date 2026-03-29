using AutoMapper;
using DomainLayer.Contracts;
using Persistence;
using Real_Estate.Web.Extensions;
using Services;
using Services.Attachment;
using Services.MappingProfiles;
using Services.PropertyServices;
using ServicesAbstracion;
using ServicesAbstracion.Attachment;
using ServicesAbstracion.PropertyAbstractions;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
namespace Real_Estate.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // To show Enums with name
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

            builder.Services.AddSwagerServices();

            builder.Services.AddInfrastructureServices(builder.Configuration);

            builder.Services.ApplicationServices();

            builder.Services.AddWebApplicationServices();

            builder.Services.AddJWTService(builder.Configuration);


            builder.Services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    policy.WithOrigins("http://localhost:3000")
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials();
                });
            });


            var app = builder.Build();
            app.UseCors();

            await app.SeedDataBaseAsync();


            app.UseCustomExcepationMiddleWare();



            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwaggerMiddleWares();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
