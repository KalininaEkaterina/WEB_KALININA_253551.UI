using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WEB_KALININA_253551.Entities;
using WEB_KALININA_253551.Services;

namespace WEB_KALININA_253551.Areas.Admin.Pages
{
    public class DeleteModel : PageModel
    {
        private readonly IProductService _productService;

        public DeleteModel(IProductService productService) => _productService = productService;

        [BindProperty]
        public WEB_KALININA_253551.Entities.Product Product { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();
            var response = await _productService.GetProductByIdAsync(id.Value);

            if (!response.Success()) return NotFound();
            Product = response.Data!;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null) return NotFound();
            await _productService.DeleteProductAsync(id.Value);
            return RedirectToPage("./Index");
        }
    }
}
