namespace WEB_KALININA_253551.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }

        public string? Image { get; set; }
        public string? ImageMimeType { get; set; }

        public int CategoryId { get; set; }

        public Category? Category { get; set; }
    }
}
