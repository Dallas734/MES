using lab6_backend.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;

namespace Tests
{
    public class BalanceServiceTest
    {
        private readonly IBalanceService _service;

        public BalanceServiceTest()
        {
            _service = new BalanceService();
        }

        [Fact]
        public void Solve_ShouldReturnOptimalStatus()
        {
            var request = TestData.SimpleRequest();

            var result = _service.Solve(request);

            result.Should().NotBeNull();
            result.Status.Should().Be("optimal");
            result.BalancedFlows.Should().HaveCount(7);
        }

        [Fact]
        public void Solve_ShouldRespectFlowBounds()
        {
            var request = TestData.SimpleRequest();

            var result = _service.Solve(request);

            result.BalancedFlows.Should().OnlyContain(f => f.Value >= f.Min && f.Value <= f.Max);
        }

        [Fact]
        public void Solve_ShouldPreserveBalanceForNodeB()
        {
            var request = TestData.SimpleRequest();

            var result = _service.Solve(request);

            var f1 = result.BalancedFlows.Single(f => f.Id == "F1").Value;
            var f2 = result.BalancedFlows.Single(f => f.Id == "F2").Value;
            var f3 = result.BalancedFlows.Single(f => f.Id == "F3").Value;

            Math.Abs(f1 - f2 - f3).Should().BeLessThan(1e-4);
        }

        [Fact]
        public void Solve_ShouldPreserveBalanceForNodeC()
        {
            var request = TestData.SimpleRequest();

            var result = _service.Solve(request);

            var f3 = result.BalancedFlows.Single(f => f.Id == "F3").Value;
            var f4 = result.BalancedFlows.Single(f => f.Id == "F4").Value;
            var f5 = result.BalancedFlows.Single(f => f.Id == "F5").Value;

            Math.Abs(f3 - f4 - f5).Should().BeLessThan(1e-4);
        }

        [Fact]
        public void Solve_ShouldPreserveBalanceForNodeD()
        {
            var request = TestData.SimpleRequest();

            var result = _service.Solve(request);

            var f5 = result.BalancedFlows.Single(f => f.Id == "F5").Value;
            var f6 = result.BalancedFlows.Single(f => f.Id == "F6").Value;
            var f7 = result.BalancedFlows.Single(f => f.Id == "F7").Value;

            Math.Abs(f5 - f6 - f7).Should().BeLessThan(1e-4);
        }
    }
}
