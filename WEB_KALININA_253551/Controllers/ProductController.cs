using Microsoft.AspNetCore.Mvc;
using WEB_KALININA_253551.Services;

namespace WEB_KALININA_253551.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductController(
            IProductService productService,
            ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Menu(string? category, int pageNo = 1)
        {
            var products = await _productService.GetProductListAsync(category, pageNo);
            var categories = await _categoryService.GetCategoryListAsync();

            ViewData["categories"] = categories.Data;

            ViewData["currentCategory"] = category;

            var selectedCategory = categories.Data?.FirstOrDefault(c => c.NormalizedName == category);
            ViewData["categoryName"] = selectedCategory?.Name ?? "Все";

            return View(products.Data);
        }
    }

}
