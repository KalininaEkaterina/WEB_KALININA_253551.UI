using WEB_KALININA_253551.Entities;
using WEB_KALININA_253551.Models;
using WEB_KALININA_253551.Services;

namespace WEB_KALININA_253551.UI.Services
{
    public class ApiCategoryService : ICategoryService
    {
        private readonly HttpClient _httpClient;

        public ApiCategoryService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ResponseData<List<Category>>> GetCategoryListAsync()
        {
            var response = await _httpClient.GetAsync("categories");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content
                    .ReadFromJsonAsync<ResponseData<List<Category>>>();
            }
            return ResponseData<List<Category>>.Error("Ошибка получения категорий");
        }
    }
}