using Microsoft.EntityFrameworkCore;
using WEB_KALININA_253551.Entities;
using WEB_KALININA_253551.Models;
using WEB_KALININA_253551.Services;
using Microsoft.AspNetCore.Http; // Необходимо для IFormFile

public class ProductService : IProductService
{
    private readonly AppDbContext _context;
    private readonly IFileService _fileService; // Добавляем поле

    // Внедряем IFileService через конструктор
    public ProductService(AppDbContext context, IFileService fileService)
    {
        _context = context;
        _fileService = fileService;
    }

    public async Task<ResponseData<ListModel<Product>>> GetProductListAsync(
        string? categoryNormalizedName,
        int pageNo = 1)
    {
        int pageSize = 3;

        var query = _context.Products.AsQueryable();
        var dataList = new ListModel<Product>();

        if (!string.IsNullOrEmpty(categoryNormalizedName))
        {
            query = query.Where(p => p.Category!.NormalizedName.Equals(categoryNormalizedName));
        }

        var count = await query.CountAsync();
        dataList.TotalPages = (int)Math.Ceiling(count / (double)pageSize);
        dataList.CurrentPage = pageNo;

        dataList.Items = await query
            .Include(p => p.Category)
            .Skip((pageNo - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return ResponseData<ListModel<Product>>.Success(dataList);
    }

    public async Task<ResponseData<Product>> GetProductByIdAsync(int id)
    {
        var product = await _context.Products
            .Include(p => p.Category) // Желательно включить категорию для деталей
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null) return ResponseData<Product>.Error("Товар не найден");
        return ResponseData<Product>.Success(product);
    }

    public async Task<ResponseData<Product>> CreateProductAsync(Product product, IFormFile? image)
    {
        if (image != null)
        {
            // Используем внедренный сервис для сохранения
            var imageUrl = await _fileService.SaveFileAsync(image);
            product.Image = imageUrl;
        }

        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return ResponseData<Product>.Success(product);
    }

    public async Task UpdateProductAsync(int id, Product product, IFormFile? image)
    {
        var existingProduct = await _context.Products.FindAsync(id);
        if (existingProduct == null) return;

        existingProduct.Name = product.Name;
        existingProduct.Description = product.Description;
        existingProduct.Price = product.Price;
        existingProduct.CategoryId = product.CategoryId;

        if (image != null)
        {
            if (!string.IsNullOrEmpty(existingProduct.Image))
            {
                var oldFileName = Path.GetFileName(existingProduct.Image);
                await _fileService.DeleteFileAsync(oldFileName);
            }

            existingProduct.Image = await _fileService.SaveFileAsync(image);
        }

        await _context.SaveChangesAsync();
    }

    public async Task DeleteProductAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product != null)
        {
            if (!string.IsNullOrEmpty(product.Image))
            {
                var fileName = Path.GetFileName(product.Image);
                await _fileService.DeleteFileAsync(fileName);
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }
    }
}