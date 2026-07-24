using E_Commerce.Application.Contracts;
using E_Commerce.Application.Profiles.ProductProfile;
using E_Commerce.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace E_Commerce.Application
{
    public static class ApplicationServicesRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // [ Way 1 ]
            //services.AddAutoMapper(c => c.AddProfiles(new[] { new ProductProfile(), }));

            // [ Way 2 ]
            services.AddAutoMapper(c => { }, typeof(ApplicationServicesRegistration).Assembly);
            
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IBasketService, BasketService>();
            services.AddSingleton<ICacheService, CacheService>();
            services.AddScoped<IAuthenticationService, AuthenticationService>();


            return services;
        }
    }
}
