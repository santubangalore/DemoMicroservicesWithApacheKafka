using SharedCommonLibrary;
using Confluent.Kafka;
using System.Text.Json;

namespace ProductApi.ProductServices
{
    public class ProductService(IProducer<Null,string> producer) : IProductService
    {
        public List<Product> Products  = [];

        public async Task AddProduct(Product product)
        {
            this.Products.Add(product);
            var result= await producer.ProduceAsync("add-product-topic", 
                new Message<Null, string> { Value = JsonSerializer.Serialize(product) });
            if(result.Status != PersistenceStatus.Persisted)
            {
                var lastProduct=Products.Last();
                Products.Remove(product);
            }
        }

        public async Task DeleteProduct(int productId)
        {
            Products.Remove(Products.FirstOrDefault(p=>p.Id == productId));
            await producer.ProduceAsync("delete-product-topic",
                new Message<Null, string> { Value = productId.ToString() });

        }

        public async Task<IEnumerable<Product>> GetAllProducts()
        {
            return Products;
        }

        public Product GetProductById(int productId)
        {
            throw new NotImplementedException();
        }
    }
}
