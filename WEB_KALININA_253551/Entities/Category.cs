using System.Text.Json.Serialization;

namespace WEB_KALININA_253551.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string NormalizedName { get; set; } = string.Empty;

        [JsonIgnore]
        public List<Product> Products { get; set; } = new();
    }
}