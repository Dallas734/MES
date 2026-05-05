using lab6_backend;
using lab6_backend.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using FluentAssertions;

namespace Tests
{
    public class BalanceApiTest : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public BalanceApiTest(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Solve_ShouldReturn200AndBalancedFlows()
        {
            var request = TestData.SimpleRequest();

            var response = await _client.PostAsJsonAsync("/api/balance/solve", request);

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var body = await response.Content.ReadFromJsonAsync<BalanceResponse>();

            body.Should().NotBeNull();
            body!.Status.Should().Be("optimal");
            body.BalancedFlows.Should().HaveCount(7);
        }
    }
}
