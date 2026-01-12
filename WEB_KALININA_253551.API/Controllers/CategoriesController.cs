using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WEB_KALININA_253551.API.Data;
using WEB_KALININA_253551.Entities;
using WEB_KALININA_253551.Models;

namespace WEB_KALININA_253551.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<ResponseData<List<Category>>>> GetCategories()
        {
            var categories = await _context.Categories.ToListAsync();
            return Ok(ResponseData<List<Category>>.Success(categories));
        }
    }
}