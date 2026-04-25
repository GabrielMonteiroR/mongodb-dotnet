using System;
using MongoDB.Driver;
using MongoExample.Entities;

namespace MongoExample.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly IMongoCollection<DynamicProduct> _collection;

    public ProductRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<DynamicProduct>("products");
    }

    public async Task Create(DynamicProduct product)
    {
        await _collection.InsertOneAsync(product);
    }

    public async Task Delete(string id)
    {
        await _collection.DeleteOneAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<DynamicProduct>> GetAll()
    {
        return await _collection.Find(_ => true).ToListAsync();
    }

    public async Task<DynamicProduct> GetById(string id)
    {
        var cursor = await _collection.FindAsync(p => p.Id == id);
        return await cursor.FirstOrDefaultAsync();
    }

    public async Task Update(string id, DynamicProduct product)
    {
       await _collection.ReplaceOneAsync(p => p.Id == id, product);
    }
}
