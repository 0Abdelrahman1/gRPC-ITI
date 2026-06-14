using Grpc.Core;
using Lab2.Payment.Server.Protos;
using static Lab2.Payment.Server.Protos.PaymentService;
using SharedLists;

namespace Lab2.Payment.Server.Services
{
    public class PaymentService(ILogger<PaymentService> _logger) : PaymentServiceBase
    {
        public override Task<DeductBalanceResponse> DeductBalance(DeductBalanceRequest request, ServerCallContext context)
        {
            _logger.LogInformation("Deducting balance for user {UserId} with amount {Amount}", request.UserId, request.Balance);

            var user = MockLists.users.SingleOrDefault(u => u.UserId == request.UserId);
            if (user == null)
            {
                _logger.LogWarning("User with ID {UserId} not found", request.UserId);
                return Task.FromResult(new DeductBalanceResponse() { Success = false, Message = "User not found" });
            }

            if (user.Balance < request.Balance)
            {
                _logger.LogWarning("Insufficient balance for user {UserId}", request.UserId);
                return Task.FromResult(new DeductBalanceResponse() { Success = false, Message = $"Insufficient balance: user[{user.Balance}], Order Total[{request.Balance}]" });
            }

            user.Balance -= request.Balance;
            _logger.LogInformation("Balance deducted successfully for user {UserId}", request.UserId);
            return Task.FromResult(new DeductBalanceResponse() { Success = true, Message = "Balance deducted successfully" });
        }
    }
}
