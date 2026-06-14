using Grpc.Core;
using Grpc.Net.Client;
using Lab2.Inventory.Server.Protos;
using Lab2.OrderService.Client.Models;
using Lab2.OrderService.Client.Protos;
using Lab2.Payment.Server.Protos;
using SharedLists;
using static Lab2.OrderService.Client.Protos.OrderService;

namespace Lab2.OrderService.Client.Services
{
    public class OrderService(ILogger<OrderService> _logger) : OrderServiceBase
    {
        public override async Task<CreateOrderResponse> CreateOrder(CreateOrderRequest request, ServerCallContext context)
        {
            var InventoryChannel = GrpcChannel.ForAddress("https://localhost:7120");
            var PaymentChannel = GrpcChannel.ForAddress("https://localhost:7056");

            var inventoryClient = new InventoryService.InventoryServiceClient(InventoryChannel);
            var paymentClient = new PaymentService.PaymentServiceClient(PaymentChannel);

            _logger.LogInformation("Received CreateOrder request for OrderId: {OrderId}", request.OrderId);

            foreach (var item in request.Items)
            {
                var updateInventoryResponse = await inventoryClient.DeductQuantityAsync(new DeductQuantityRequest
                {
                    ItemId = item.ItemId,
                    Quantity = item.Quantity
                });
                if (!updateInventoryResponse.Success)
                {
                    _logger.LogWarning("Failed to deduct quantity for ItemId: {ItemId}. Message: {Message}", item.ItemId, updateInventoryResponse.Message);
                    return await Task.FromResult(new CreateOrderResponse
                    {
                        Success = false,
                        Message = $"Failed to deduct quantity for ItemId: {item.ItemId}. Message: {updateInventoryResponse.Message}"
                    });
                }
            }
            var orderTotal = request.Items.Sum(i => (MockLists.items.FirstOrDefault(item => item.ItemId == i.ItemId)?.Price ?? 0) * i.Quantity);
            var checkBalanceResponse = await paymentClient.DeductBalanceAsync(new DeductBalanceRequest
            {
                UserId = request.UserId,
                Balance = orderTotal
            });

            if (!checkBalanceResponse.Success)
            {
                _logger.LogWarning("Failed to deduct balance for UserId: {UserId}. Message: {Message}", request.UserId, checkBalanceResponse.Message);
                return await Task.FromResult(new CreateOrderResponse
                {
                    Success = false,
                    Message = $"Failed to deduct balance for UserId: {request.UserId}. Message: {checkBalanceResponse.Message}"
                });
            }

            return await Task.FromResult(new CreateOrderResponse
            {
                Success = true,
                Message = "Order created successfully"
            });
        }
    }
}
