using BlazorServerApp.Application.Abstractions.Auth;
using BlazorServerApp.Application.Mapping;
using BlazorServerApp.Application.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace BlazorServerApp.Application.Extensions
{
    public static class ServiceCollectionExternsion
    {

        public static void AddApplication(this IServiceCollection services)
        {
            var applicationAssembly = typeof(ServiceCollectionExternsion).Assembly;
            //services.AddScoped<IRestaurantsService, RestaurantsService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IProductService, ProductService>();
            //services.AddAutoMapper(Assembly.GetExecutingAssembly());
            // services.AddAutoMapper(services.GetType().Assembly);
            //services.AddAutoMapper(typeof(ProductProfile));

           // services.AddAutoMapper(typeof(ProductProfile).Assembly);
            services.AddAutoMapper(applicationAssembly);
            // services.AddValidatorsFromAssembly(applicationAssembly);



        }

    }
}
