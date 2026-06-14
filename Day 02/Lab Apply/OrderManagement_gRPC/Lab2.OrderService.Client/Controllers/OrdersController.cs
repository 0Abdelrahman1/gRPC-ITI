using Grpc.Net.Client;
using Lab2.Inventory.Server.Protos;
using Lab2.OrderService.Client.Models;
using Lab2.Payment.Server.Protos;
using Microsoft.AspNetCore.Mvc;
using SharedLists;

namespace Lab2.OrderService.Client.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        [HttpPost("MakeOrder")]
        public async Task<IActionResult> MakeOrder([FromBody] Order order)
        {
            var InventoryChannel = GrpcChannel.ForAddress("https://localhost:7120");
            var PaymentChannel = GrpcChannel.ForAddress("https://localhost:7056");

            var inventoryClient = new InventoryService.InventoryServiceClient(InventoryChannel);
            var paymentClient = new PaymentService.PaymentServiceClient(PaymentChannel);


            foreach (var item in order.Items)
            {
                var updateInventoryResponse = await inventoryClient.DeductQuantityAsync(new DeductQuantityRequest
                {
                    ItemId = item.ItemId,
                    Quantity = item.Quantity
                });
                if (!updateInventoryResponse.Success)
                {
                    return BadRequest(updateInventoryResponse.Message);
                }
            }

            var orderTotal = order.Items.Sum(i => (MockLists.items.FirstOrDefault(item => item.ItemId == i.ItemId)?.Price ?? 0) * i.Quantity);
            var checkBalanceResponse = await paymentClient.DeductBalanceAsync(new DeductBalanceRequest
            {
                UserId = order.UserId,
                Balance = orderTotal
            });
            
            if (!checkBalanceResponse.Success)
            {
                return BadRequest(checkBalanceResponse.Message);
            }

            return Ok(order);
        }
    }
}