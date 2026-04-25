using System;

namespace MongoExample.Dtos;

public record CreateProductRequest
{
    public string Sku { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public Dictionary<string, string>? Specifications { get; set; } 
}

