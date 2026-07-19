using Confluent.Kafka;
using SharedCommonLibrary;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace OrderApi.OrderServices
{
    public interface IOrderService
    {
        Task StartConsumingService();
        void AddOrder(Order order);
        Task<List<Product>> GetProducts();
        List<OrderSummary> GetOrderSummary();
    }

    public class OrderService (IConsumer<Null, string> _consumer): IOrderService
    {
        private string AddProductTopic = "add-product-topic";
        private string DeleteProductTopic = "delete-product-topic";

        private readonly List<Order> Orders = new();
        private readonly List<Product> Products = new();
      
        public async Task StartConsumingService()
        {
           await Task.Delay(20); // Wait for the consumer to be ready

            _consumer.Subscribe([AddProductTopic,DeleteProductTopic]);

            while (true)
            {
                var consumeResult = _consumer.Consume();
                if(!string.IsNullOrEmpty(consumeResult.Message.Value))
                {
                    if(consumeResult.Topic == AddProductTopic)
                    {
                        var product = JsonSerializer.Deserialize<Product>(consumeResult.Message.Value);
                        if(product != null)
                        {
                            Products.Add(product);
                        }
                    }
                    else if(consumeResult.Topic == DeleteProductTopic)
                    {
                        if(int.TryParse(consumeResult.Message.Value, out int productId))
                        {
                            var productToRemove = Products.FirstOrDefault(p => p.Id == productId);
                            if(productToRemove != null)
                            {
                                Products.Remove(productToRemove);
                            }
                        }
                    }
                    ConsoleProduct();
                }
            }
        }

        private void ConsoleProduct()
        {
            Console.Clear();
            foreach (var product in Products)
            {
                Console.WriteLine($"Id: {product.Id}, Name: {product.Name}, Price: {product.Price}");
            }
        }
        
        public void AddOrder(Order order)
        {
            Orders.Add(order);
        }

        public async Task<List<Product>> GetProducts()
        {
            return await Task.FromResult(this.Products);
        }

       
        public List<OrderSummary> GetOrderSummary()
        {
            var orderSummaries = from order in Orders
                                 join product in Products on order.ProductId equals product.Id
                                 select new OrderSummary
                                 {
                                     ProductName = product.Name,
                                     OrderQuantity = order.Quantity,
                                 };
            return orderSummaries.ToList();
        }
    }
}
