namespace MongoExample.Dtos;

public record UpdateProductRequest
{
    public string Sku { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    // E aqui também
    public Dictionary<string, string>? Specifications { get; set; }
}
