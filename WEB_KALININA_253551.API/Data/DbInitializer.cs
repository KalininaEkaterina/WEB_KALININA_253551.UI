using WEB_KALININA_253551.Entities;

namespace WEB_KALININA_253551.API.Data
{
    public static class DbInitializer
    {
        public static async Task SeedData(AppDbContext context)
        {
            if (context.Categories.Any()) return;

            var categories = new List<Category>
            {
                new() { Name="Телефоны", NormalizedName="phones"},
                new() { Name="Ноутбуки", NormalizedName="laptops"},
                new() { Name="Планшеты", NormalizedName="tablets"},
                new() { Name="Аксессуары", NormalizedName="accessories"},
                new() { Name="Аудио", NormalizedName="audio"}
            };

            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();

            var products = new List<Product>
            {
                new Product { Name="iPhone 15 Pro", Description="Титановый корпус", Price=3900, Image="images/iphone.jpg", Category=categories[0] },
                new Product { Name="Samsung S24 Ultra", Description="AI камера", Price=3750, Image="images/samsung.jpg", Category=categories[0] },
                new Product { Name="Pixel 8 Pro", Description="Лучшие фото", Price=2900, Image="images/pixel.jpg", Category=categories[0] },
                new Product { Name="Xiaomi 14 Ultra", Description="Оптика Leica", Price=3400, Image="images/xiaomi.jpg", Category=categories[0] },
                new Product { Name="iPhone 13", Description="Классический выбор", Price=2100, Image="images/iphone13.jpg", Category=categories[0] },
                new Product { Name="Nothing Phone (2)", Description="Уникальный дизайн", Price=2300, Image="images/nothing.jpg", Category=categories[0] },

                new Product { Name="MacBook Air M3", Description="Бесшумный", Price=4800, Image="images/macbookair.jpg", Category=categories[1] },
                new Product { Name="MacBook Pro 14", Description="Для профи", Price=7200, Image="images/macbook.jpg", Category=categories[1] },
                new Product { Name="ASUS ROG Zephyrus", Description="Игровой", Price=6500, Image="images/asus.jpg", Category=categories[1] },
                new Product { Name="Huawei MateBook X", Description="Ультратонкий", Price=4200, Image="images/matebook.jpg", Category=categories[1] },
                new Product { Name="Lenovo Legion 5", Description="Охлаждение", Price=4600, Image="images/lenovo.jpg", Category=categories[1] },
                new Product { Name="Dell XPS 13", Description="Безрамочный", Price=5100, Image="images/dell.jpg", Category=categories[1] },

                new Product { Name="iPad Pro M2", Description="Заменяет ПК", Price=3800, Image="images/ipad.jpg", Category=categories[2] },
                new Product { Name="Galaxy Tab S9", Description="Защищен от воды", Price=2900, Image="images/tab.jpg", Category=categories[2] },
                new Product { Name="Xiaomi Pad 6", Description="Экран 144 Гц", Price=1400, Image="images/xiaomipad.jpg", Category=categories[2] },
                new Product { Name="iPad Air", Description="Баланс цены", Price=2400, Image="images/ipadair.jpg", Category=categories[2] },

                new Product { Name="Logitech MX Master 3S", Description="Для работы", Price=380, Image="images/mouse.jpg", Category=categories[3] },
                new Product { Name="Keychron K3", Description="Механика", Price=450, Image="images/keyboard.jpg", Category=categories[3] },
                new Product { Name="Apple Magic Trackpad", Description="Жесты macOS", Price=520, Image="images/trackpad.jpg", Category=categories[3] },
                new Product { Name="Разветвитель USB-C", Description="10 в 1", Price=180, Image="images/hub.jpg", Category=categories[3] },

                new Product { Name="AirPods Pro 2", Description="Шумоподавление", Price=850, Image="images/airpods.jpg", Category=categories[4] },
                new Product { Name="Sony WH-1000XM5", Description="Лидер звука", Price=1350, Image="images/sony.jpg", Category=categories[4] },
                new Product { Name="Marshall Emberton II", Description="Стильная колонка", Price=650, Image="images/marshall.jpg", Category=categories[4] },
                new Product { Name="Yandex Station 2", Description="С Алисой", Price=550, Image="images/yandex.jpg", Category=categories[4] }
            };

            await context.Products.AddRangeAsync(products);
            await context.SaveChangesAsync();
        }
    }
}