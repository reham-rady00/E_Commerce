using E_Commerce.API.Extensions;
using E_Commerce.Application;
using E_Commerce.Application.Profiles.ProductProfile;
using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure;
using E_Commerce.Infrastructure.Identity.Entities;
using E_Commerce.Infrastructure.Identity.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.FileProviders;
using System.Threading.Tasks;
namespace E_Commerce.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();

            // Add Extentions services
            builder.Services.AddInfraStructureServices(builder.Configuration);
            builder.Services.AddApplicationServices();

            builder.Services.Configure<UrlSettings>(builder.Configuration.GetSection("UrlSettings"));
            builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JWT"));

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // moved into InfrastructureServicesRegistration
            // builder.Services.AddIdentity<ApplicationUser, IdentityRole>(); // common for MVC
            // builder.Services.AddIdentityCore<ApplicationUser>()               // common for API
            //   .AddRoleManager<RoleManager<IdentityRole>>();

            var app = builder.Build();

            // moved onto extention class (WebApplicationExtensions)
            // using var scope = app.Services.CreateScope();
            // var seeder = scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("Catalog");
            // await seeder.SeedDataAsync();
            await app.SeedAndMigrationDataAsync();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(Path.Combine(builder.Environment.ContentRootPath, "Files")),
                RequestPath = "/Files"
            });

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
