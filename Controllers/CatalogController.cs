using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MongoExample.Dtos;
using MongoExample.Entities;
using MongoExample.Repositories;

namespace MongoExample.Controllers
{
    [Route("api/catalog")]
    [ApiController]
    public class CatalogController : ControllerBase
    {
        private readonly IProductRepository _productRepository;

        public CatalogController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        [HttpPost]
        public async Task<IActionResult> CreateProductAsync([FromBody] CreateProductRequest request)
        {
            var product = new DynamicProduct(request.Sku, request.Name, request.Price);

            if (request.Specifications != null && request.Specifications.Any())
            {
                product.SetSpecifications(request.Specifications);
            }

            await _productRepository.Create(product);
            
            return Ok(product); 
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DynamicProduct>>> GetProductsAsync()
        {
            var products = await _productRepository.GetAll();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DynamicProduct>> GetProductByIdAsync(string id)
        {
            var product = await _productRepository.GetById(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

       [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateProductAsync(string id, [FromBody] UpdateProductRequest request)
        {
            var existingProduct = await _productRepository.GetById(id);
            if (existingProduct == null)
            {
                return NotFound();
            }

            existingProduct.UpdateInfo(request.Sku, request.Name, request.Price);

            if (request.Specifications != null)
            {
                existingProduct.SetSpecifications(request.Specifications);
            }

            await _productRepository.Update(id, existingProduct);
            
            return NoContent();
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteProductAsync(string id)
        {
            var product = await _productRepository.GetById(id);
            if (product == null)
            {
                return NotFound();
            }

            await _productRepository.Delete(id);
            return NoContent();
        }
    }
}