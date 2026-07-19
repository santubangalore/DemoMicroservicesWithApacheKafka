using SharedCommonLibrary;

namespace ProductApi.ProductServices
{
    public interface IProductService
    {
        Task AddProduct(Product product);
        Task DeleteProduct(int productId);
        Product GetProductById(int productId);
        Task<IEnumerable<Product>> GetAllProducts();
    }
}
