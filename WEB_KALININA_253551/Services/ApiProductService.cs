using WEB_KALININA_253551.Entities;
using WEB_KALININA_253551.Models;
using WEB_KALININA_253551.Services;

namespace WEB_KALININA_253551.UI.Services
{
    public class ApiProductService : IProductService
    {
        private readonly HttpClient _httpClient;
        private readonly IFileService _fileService; // Внедряем сервис файлов

        public ApiProductService(HttpClient httpClient, IFileService fileService)
        {
            _httpClient = httpClient;
            _fileService = fileService;
        }

        public async Task<ResponseData<ListModel<Product>>> GetProductListAsync(string? category, int pageNo = 1)
        {
            var route = $"products?category={category}&pageNo={pageNo}";

            var response = await _httpClient.GetAsync(route);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content
                    .ReadFromJsonAsync<ResponseData<ListModel<Product>>>();
            }
            return ResponseData<ListModel<Product>>.Error("Ошибка получения списка товаров");
        }

        public async Task<ResponseData<Product>> GetProductByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"products/{id}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content
                    .ReadFromJsonAsync<ResponseData<Product>>();
            }

            return ResponseData<Product>.Error($"Ошибка: {response.StatusCode}");
        }

        public async Task<ResponseData<Product>> CreateProductAsync(Product product, IFormFile? image)
        {
            var content = new MultipartFormDataContent();

            content.Add(new StringContent(product.Name), "Name");
            content.Add(new StringContent(product.Description), "Description");
            content.Add(new StringContent(product.Price.ToString()), "Price");
            content.Add(new StringContent(product.CategoryId.ToString()), "CategoryId");

            if (image != null)
            {
                var streamContent = new StreamContent(image.OpenReadStream());
                content.Add(streamContent, "Image", image.FileName);
            }

            var response = await _httpClient.PostAsync("products", content);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<ResponseData<Product>>();
            }

            return ResponseData<Product>.Error("Не удалось создать объект");
        }

        public async Task UpdateProductAsync(int id, Product product, IFormFile? image)
        {
            var content = new MultipartFormDataContent();
            content.Add(new StringContent(product.Name), "Name");
            content.Add(new StringContent(product.Description), "Description");
            content.Add(new StringContent(product.Price.ToString()), "Price");
            content.Add(new StringContent(product.CategoryId.ToString()), "CategoryId");

            if (image != null)
            {
                var streamContent = new StreamContent(image.OpenReadStream());
                content.Add(streamContent, "Image", image.FileName);
            }

            await _httpClient.PutAsync($"products/{id}", content);
        }

        public async Task DeleteProductAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"products/{id}");

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Не удалось удалить объект в API");
            }
        }
    }
}