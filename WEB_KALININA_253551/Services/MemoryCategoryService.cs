using WEB_KALININA_253551.Entities;
using WEB_KALININA_253551.Models;
using WEB_KALININA_253551.Services;

public class MemoryCategoryService : ICategoryService
{
    public Task<ResponseData<List<Category>>> GetCategoryListAsync()
    {
        var categories = new List<Category>
        {
            new() {Id=1, Name="Телефоны", NormalizedName="phones"},
            new() {Id=2, Name="Ноутбуки", NormalizedName="laptops"},
            new() {Id=3, Name="Планшеты", NormalizedName="tablets"},
            new() {Id=4, Name="Аксессуары", NormalizedName="accessories"},
            new() {Id=5, Name="Аудио", NormalizedName="audio"}
        };
        return Task.FromResult(ResponseData<List<Category>>.Success(categories));
    }
}