using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WEB_KALININA_253551.Entities;
using WEB_KALININA_253551.Services;

namespace WEB_KALININA_253551.Areas.Admin.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IProductService _productService;

        public IndexModel(IProductService productService)
        {
            _productService = productService;
        }

        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }

        public List<WEB_KALININA_253551.Entities.Product> Product { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public int PageNo { get; set; } = 1;
        public async Task OnGetAsync()
        {
            var response = await _productService.GetProductListAsync(null, PageNo);

            if (response.Success() && response.Data != null)
            {
                Product = response.Data.Items;
            }
            else
            {
                Product = new List<WEB_KALININA_253551.Entities.Product>();
            }
        }
    }
}