using lab6_data_service.Dtos;

namespace lab6_data_service.Services
{
    public class SolverClient
    {
        private readonly HttpClient _httpClient;

        public SolverClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<SolverBalanceResponse> SolveAsync(SolverBalanceRequest request, CancellationToken ct = default)
        {
            var response = await _httpClient.PostAsJsonAsync("/api/balance/solve", request, ct);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<SolverBalanceResponse>(cancellationToken: ct);
            if (result is null)
                throw new InvalidOperationException("Empty response from solver");

            return result;
        }
    }
}
