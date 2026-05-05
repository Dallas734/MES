using lab6_backend.Models;

namespace lab6_backend.Services
{
    public interface IBalanceService
    {
        BalanceResponse Solve(BalanceRequest request);
    }
}
