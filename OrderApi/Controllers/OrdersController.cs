using Microsoft.AspNetCore.Mvc;
using OrderApi.OrderServices;
using SharedCommonLibrary;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace OrderApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController(IOrderService orderService) : ControllerBase
    {
        [HttpGet("start-consuming-service")]
        public async Task<IActionResult> StartService()
        {
            orderService.StartConsumingService();
            return Ok("Started consuming service");
        }

        [HttpGet("get-products")]
        public async Task<IActionResult> GetProducts()
        {
            var product=await orderService.GetProducts();
            return product==null?NotFound(): Ok(product);
        }

        [HttpPost("add-order")]
        public async Task<IActionResult> AddOrder(Order order)
        {
            orderService.AddOrder(order);
            return Ok("Order added successfully");
        }

        [HttpGet("get-order-summary")]
        public async Task<IActionResult> GetOrderSummary()
        {
            var orderSummary = orderService.GetOrderSummary();
            return orderSummary==null?NotFound(): Ok(orderSummary);
        }
    }
}
