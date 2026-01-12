using Microsoft.EntityFrameworkCore;
using WEB_KALININA_253551.API.Data;
using WEB_KALININA_253551.Entities;
using WEB_KALININA_253551.Models;
using WEB_KALININA_253551.Services;

namespace WEB_KALININA_253551.API.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;

        public CategoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ResponseData<List<Category>>> GetCategoryListAsync()
        {
            var categories = await _context.Categories.ToListAsync();
            return ResponseData<List<Category>>.Success(categories);
        }
    }
}