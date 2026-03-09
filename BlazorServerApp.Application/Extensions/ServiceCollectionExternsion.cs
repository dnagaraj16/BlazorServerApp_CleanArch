using BlazorServerApp.Application.Abstractions.Auth;
using BlazorServerApp.Application.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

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

            services.AddAutoMapper(applicationAssembly);
           // services.AddValidatorsFromAssembly(applicationAssembly);



        }

    }
}
