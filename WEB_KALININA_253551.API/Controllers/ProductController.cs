using Microsoft.AspNetCore.Mvc;
using WEB_KALININA_253551.Entities;
using WEB_KALININA_253551.Models;
using WEB_KALININA_253551.Services;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<ActionResult<ResponseData<ListModel<Product>>>> GetProducts(string? category, int pageNo = 1)
    {
        return Ok(await _productService.GetProductListAsync(category, pageNo));
    }
}