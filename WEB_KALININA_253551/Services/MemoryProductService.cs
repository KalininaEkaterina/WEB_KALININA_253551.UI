using WEB_KALININA_253551.Entities;
using WEB_KALININA_253551.Models;

namespace WEB_KALININA_253551.Services
{
    public class MemoryProductService : IProductService
    {
        private readonly List<Product> _products;
        private readonly List<Category> _categories;
        private readonly int _itemsPerPage;

        public MemoryProductService(
            IConfiguration config,
            ICategoryService categoryService)
        {
            _itemsPerPage = config.GetValue<int>("ItemsPerPage", 3);
            _categories = categoryService.GetCategoryListAsync().Result.Data!;
            _products = SetupData();
        }

        private List<Product> SetupData() =>
            new()
            {
                new Product { Id=1, Name="iPhone 15 Pro", Description="Титановый корпус, чип A17 Pro", Price=3900, Image="images/iphone.jpg", Category=_categories[0] },
                new Product { Id=2, Name="Samsung S24 Ultra", Description="AI камера и встроенный стилус", Price=3750, Image="images/samsung.jpg", Category=_categories[0] },
                new Product { Id=3, Name="Pixel 8 Pro", Description="Чистый Android и лучшие фото", Price=2900, Image="images/pixel.jpg", Category=_categories[0] },
                new Product { Id=4, Name="Xiaomi 14 Ultra", Description="Оптика Leica и быстрая зарядка", Price=3400, Image="images/xiaomi.jpg", Category=_categories[0] },
                new Product { Id=5, Name="iPhone 13", Description="Классический выбор", Price=2100, Image="images/iphone13.jpg", Category=_categories[0] },
                new Product { Id=6, Name="Nothing Phone (2)", Description="Уникальный дизайн интерфейса", Price=2300, Image="images/nothing.jpg", Category=_categories[0] },

                new Product { Id=7, Name="MacBook Air M3", Description="Бесшумный и очень быстрый", Price=4800, Image="images/macbookair.jpg", Category=_categories[1] },
                new Product { Id=8, Name="MacBook Pro 14", Description="Для профессиональной работы", Price=7200, Image="images/macbook.jpg", Category=_categories[1] },
                new Product { Id=9, Name="ASUS ROG Zephyrus", Description="Мощный игровой ноутбук", Price=6500, Image="images/asus.jpg", Category=_categories[1] },
                new Product { Id=10, Name="Huawei MateBook X", Description="Ультратонкий и легкий", Price=4200, Image="images/matebook.jpg", Category=_categories[1] },
                new Product { Id=11, Name="Lenovo Legion 5", Description="Лучшее охлаждение в классе", Price=4600, Image="images/lenovo.jpg", Category=_categories[1] },
                new Product { Id=12, Name="Dell XPS 13", Description="Безрамочный InfinityEdge дисплей", Price=5100, Image="images/dell.jpg", Category=_categories[1] },

                new Product { Id=13, Name="iPad Pro M2", Description="Заменяет компьютер", Price=3800, Image="images/ipad.jpg", Category=_categories[2] },
                new Product { Id=14, Name="Galaxy Tab S9", Description="Защищен от воды и пыли", Price=2900, Image="images/tab.jpg", Category=_categories[2] },
                new Product { Id=15, Name="Xiaomi Pad 6", Description="Отличный экран 144 Гц", Price=1400, Image="images/xiaomipad.jpg", Category=_categories[2] },
                new Product { Id=16, Name="iPad Air", Description="Баланс цены и мощности", Price=2400, Image="images/ipadair.jpg", Category=_categories[2] },

                new Product { Id=17, Name="Logitech MX Master 3S", Description="Лучшая мышь для работы", Price=380, Image="images/mouse.jpg", Category=_categories[3] },
                new Product { Id=18, Name="Keychron K3", Description="Механическая Slim клавиатура", Price=450, Image="images/keyboard.jpg", Category=_categories[3] },
                new Product { Id=19, Name="Apple Magic Trackpad", Description="Удобные жесты macOS", Price=520, Image="images/trackpad.jpg", Category=_categories[3] },
                new Product { Id=20, Name="Разветвитель USB-C", Description="10 в 1 для ноутбука", Price=180, Image="images/hub.jpg", Category=_categories[3] },

                new Product { Id=21, Name="AirPods Pro 2", Description="Лучшее шумоподавление", Price=850, Image="images/airpods.jpg", Category=_categories[4] },
                new Product { Id=22, Name="Sony WH-1000XM5", Description="Лидер среди наушников", Price=1350, Image="images/sony.jpg", Category=_categories[4] },
                new Product { Id=23, Name="Marshall Emberton II", Description="Стильная портативная колонка", Price=650, Image="images/marshall.jpg", Category=_categories[4] },
                new Product { Id=24, Name="Yandex Station 2", Description="С Алисой и Zigbee", Price=550, Image="images/yandex.jpg", Category=_categories[4] }
            };

        public Task<ResponseData<ListModel<Product>>> GetProductListAsync(
            string? category,
            int pageNo = 1)
        {
            var query = _products
                .Where(p => category == null ||
                            p.Category!.NormalizedName == category)
                .ToList();

            var totalPages =
                (int)Math.Ceiling(query.Count / (double)_itemsPerPage);

            var items = query
                .Skip((pageNo - 1) * _itemsPerPage)
                .Take(_itemsPerPage)
                .ToList();

            return Task.FromResult(
                ResponseData<ListModel<Product>>.Success(
                    new ListModel<Product>
                    {
                        Items = items,
                        CurrentPage = pageNo,
                        TotalPages = totalPages
                    }));
        }
        public Task<ResponseData<Product>> GetProductByIdAsync(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            return Task.FromResult(product != null
                ? ResponseData<Product>.Success(product)
                : ResponseData<Product>.Error("Товар не найден"));
        }

        public Task<ResponseData<Product>> CreateProductAsync(Product product, IFormFile? image)
        {
            throw new NotImplementedException();
        }

        public Task UpdateProductAsync(int id, Product product, IFormFile? image)
        {
            throw new NotImplementedException();
        }

        public Task DeleteProductAsync(int id)
        {
            throw new NotImplementedException();
        }
    }

}
