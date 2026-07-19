using Microsoft.AspNetCore.Mvc;
using ProductApi.ProductServices;
using SharedCommonLibrary;

namespace ProductApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductController(IProductService productService, ILogger<ProductController> logger) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await productService.GetAllProducts();
            logger.LogInformation($"Retrieved {products.Count()} products.");
            return Ok(products);
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct(Product product)
        {
           await productService.AddProduct(product);
           logger.LogInformation($"Product added: {product.Name}");
           return Created();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            await productService.DeleteProduct(id);
            logger.LogInformation($"Product deleted: {id}");
            return NoContent();
        }
    }
}
