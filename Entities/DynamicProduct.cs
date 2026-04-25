using System;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using System.ComponentModel.DataAnnotations;

namespace MongoExample.Entities;

[BsonIgnoreExtraElements] // Ignora campos extras que chegarem a entidade.
public class DynamicProduct
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; private set; }
    [Required]
    [BsonElement("sku")] //Stock keeping Unit
    public string Sku { get; private set; }
    [Required]
    [BsonElement("name")]
    public string Name { get; private set; }
    [Required]
    [BsonElement("price")]
    public decimal Price { get; private set; }
    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public Dictionary<string, string> Specifications { get; private set; }

    public DynamicProduct(string sku, string name, decimal price)
    {
        Sku = sku;
        Name = name;
        Price = price;
        CreatedAt = DateTime.Now;
    }

    public void UpdateInfo(string sku, string name, decimal price)
    {
        Sku = sku;
        Name = name;
        Price = price;
        UpdatedAt = DateTime.Now;
    }

    public void SetSpecifications(Dictionary<string, string> newSpecifications)
    {
        // Se vier nulo da requisição, garante que inicialize um dicionário vazio
        Specifications = newSpecifications ?? new Dictionary<string, string>();
    }
}