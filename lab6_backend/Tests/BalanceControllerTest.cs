using lab6_backend.Controllers;
using lab6_backend.Models;
using lab6_backend.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;

namespace Tests
{
    public class BalanceControllerTest
    {
        [Fact]
        public void Solve_ShouldReturnOk_WithResponse()
        {
            var request = TestData.SimpleRequest();

            var expectedResponse = new BalanceResponse
            {
                Status = "optimal",
                BalancedFlows = request.Flows
            };

            var serviceMock = new Mock<IBalanceService>();
            serviceMock.Setup(s => s.Solve(request)).Returns(expectedResponse);

            var controller = new BalanceController(serviceMock.Object);

            var result = controller.Solve(request);

            // Исправление: используем Should() для result, а не result.Result
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult.Value.Should().BeEquivalentTo(expectedResponse);
        }
    }
}
