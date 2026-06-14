using Grpc.Core;
using Lab1.Balance.Server.Protos;
using SharedLists;
using static Lab1.Balance.Server.Protos.PaymentService;

namespace Lab1.Balance.Server.Services
{
    public class PaymentHandlerService(ILogger<PaymentHandlerService> _logger) : PaymentServiceBase
    {
        public override Task<DeductResponse> DeductBalance(DeductRequest request, ServerCallContext context)
        {
            _logger.LogInformation("Deducting balance for user {UserId} with amount {Amount}", request.UserId, request.Balance);

            var user = MockLists.users.SingleOrDefault(u => u.UserId == request.UserId);
            if (user == null)
            {
                _logger.LogWarning("User with ID {UserId} not found", request.UserId);
                return Task.FromResult(new DeductResponse() { Success = false, Message = "User not found" });
            }

            if (user.Balance < request.Balance)
            {
                _logger.LogWarning("Insufficient balance for user {UserId}", request.UserId);
                return Task.FromResult(new DeductResponse() { Success = false, Message = $"Insufficient balance: user[{user.Balance}], Order Total[{request.Balance}]" });
            }

            user.Balance -= request.Balance;
            _logger.LogInformation("Balance deducted successfully for user {UserId}", request.UserId);
            return Task.FromResult(new DeductResponse() { Success = true, Message = "Balance deducted successfully" } );
        }
    }
}
