using WEB_KALININA_253551.Entities;
using WEB_KALININA_253551.Models;

namespace WEB_KALININA_253551.Services
{
    public interface IProductService
    {
        Task<ResponseData<ListModel<Product>>> GetProductListAsync(
            string? categoryNormalizedName,
            int pageNo = 1
        );
        Task<ResponseData<Product>> GetProductByIdAsync(int id); 
        Task<ResponseData<Product>> CreateProductAsync(Product product, IFormFile? image);
        Task UpdateProductAsync(int id, Product product, IFormFile? image); 
        Task DeleteProductAsync(int id);
    }
}
