using System;
using MongoExample.Entities;

namespace MongoExample.Repositories;

public interface IProductRepository
{
    Task Create(DynamicProduct product);
    Task<DynamicProduct> GetById(string id);
    Task<IEnumerable<DynamicProduct>> GetAll();
    Task Update(string id, DynamicProduct product);
    Task Delete(string id);
}
