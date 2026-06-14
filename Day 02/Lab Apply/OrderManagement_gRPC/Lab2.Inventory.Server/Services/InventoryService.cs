using Grpc.Core;
using Lab2.Inventory.Server.Protos;
using SharedLists;
using static Lab2.Inventory.Server.Protos.InventoryService;

namespace Lab2.Inventory.Server.Services
{
    public class InventoryService(ILogger<InventoryService> _logger) : InventoryServiceBase
    {
        public override Task<DeductQuantityResponse> DeductQuantity(DeductQuantityRequest request, ServerCallContext context)
        {
            _logger.LogInformation("Deducting quantity for product {ItemId} with amount {Quantity}", request.ItemId, request.Quantity);

            var item = MockLists.items.SingleOrDefault(i => i.ItemId == request.ItemId);
            if (item == null)
            {
                _logger.LogWarning("Item {ItemId} not found", request.ItemId);
                return Task.FromResult(new DeductQuantityResponse() { Success = false, Message = "Item not found" });
            }

            if (item.Quantity < request.Quantity)
            {
                _logger.LogWarning("Insufficient quantity for item {ItemId}", request.ItemId);
                return Task.FromResult(new DeductQuantityResponse() { Success = false, Message = "Insufficient quantity" });
            }

            item.Quantity -= request.Quantity;
            _logger.LogInformation("Quantity deducted successfully for item {ItemId}", request.ItemId);
            return Task.FromResult(new DeductQuantityResponse() { Success = true, Message = "Quantity deducted successfully" });
        }
    }
}
