using WEB_KALININA_253551.Services;
using static WEB_KALININA_253551.Services.ICategoryService;
using static WEB_KALININA_253551.Services.IProductService;

namespace WEB_KALININA_253551.Extensions
{
    public static class HostingExtensions
    {
        public static void RegisterCustomServices(
        this WebApplicationBuilder builder)
        {
            builder.Services.AddScoped<ICategoryService, MemoryCategoryService>();
            builder.Services.AddScoped<IProductService, MemoryProductService>();
        }
    }
}
