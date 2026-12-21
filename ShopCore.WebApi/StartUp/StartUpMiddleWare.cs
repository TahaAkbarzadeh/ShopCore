using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using ShopCore.Core.RepositoryContracts;
using ShopCore.Core.ServiceContracts.CategoryService;
using ShopCore.Core.ServiceContracts.ProductServices;
using ShopCore.Core.Services;
using ShopCore.Core.Services.CategoryServices;
using ShopCore.Core.Services.ProductServices;
using ShopCore.Infrastucture.Data;
using ShopCore.Infrastucture.Repositories;
using System.Threading.Tasks;

namespace ShopCore.WebApi.StartUp
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public static class StartUpMiddleWareExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddControllers();
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });
            //Repository Layers
            services.AddScoped<IProductRepository, ProductRepository>();    
            services.AddScoped<ICategoryRepository, CategoryRepositiry>();    
            //Services
            services.AddScoped<IProductServiceAdder, ProductServiceAdder>();
            services.AddScoped<IProductServiceDeleter, ProductServiceDeleter>();
            services.AddScoped<IProductServiceGetter, ProductServiceGetter>();
            services.AddScoped<IProductServiceUpdater, ProductServiceUpdater>();
            //-----------------------------------------------------------------
            services.AddScoped<ICategoryServiceAdder, CategoryServiceAdder>();
            services.AddScoped<ICategoryServiceDeleter, CategoryServiceDeleter>();
            services.AddScoped<ICategoryServiceGetter, CategoryServiceGetter>();
            services.AddScoped<ICategoryServiceUpdater, CategoryServiceUpdater>();
            return services;
        }
    }
}
