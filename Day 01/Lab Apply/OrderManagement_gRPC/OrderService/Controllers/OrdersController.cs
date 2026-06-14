using Grpc.Net.Client;
using Lab1.Balance.Server.Protos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderService.Models;
using Lab1.Balance.Server.Protos;
using Lab1.Inventory.Server.Protos;
using SharedLists;

namespace OrderService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        [HttpPost("MakeOrder")]
        public async Task<IActionResult> MakeOrder([FromBody] Order order)
        {
            var InventoryChannel = GrpcChannel.ForAddress("https://localhost:7228");
            var PaymentChannel = GrpcChannel.ForAddress("https://localhost:7275");

            var inventoryClient = new InventoryService.InventoryServiceClient(InventoryChannel);
            var paymentClient = new PaymentService.PaymentServiceClient(PaymentChannel);


            var orderTotal = order.Items.Sum(i => (MockLists.items.FirstOrDefault(item => item.ItemId == i.ItemId)?.Price ?? 0) * i.Quantity);
            var checkBalanceResponse = await paymentClient.DeductBalanceAsync(new Lab1.Balance.Server.Protos.DeductRequest
            {
                UserId = order.UserId,
                Balance = orderTotal
            });
            
            if (!checkBalanceResponse.Success)
            {
                return BadRequest(checkBalanceResponse.Message);
            }


            foreach (var item in order.Items)
            {
                var updateInventoryResponse = await inventoryClient.DeductQuantityAsync(new Lab1.Inventory.Server.Protos.DeductRequest
                {
                    ItemId = item.ItemId,
                    Quantity = item.Quantity
                });
                if (!updateInventoryResponse.Success)
                {
                    return BadRequest(updateInventoryResponse.Message);
                }
            }

            return Ok(order);
        }
    }
}