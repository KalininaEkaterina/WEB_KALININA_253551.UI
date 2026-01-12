using WEB_KALININA_253551.Entities;
using WEB_KALININA_253551.Models;

namespace WEB_KALININA_253551.Services
{
    public interface ICategoryService
    {
        Task<ResponseData<List<Category>>> GetCategoryListAsync();
    }
}
