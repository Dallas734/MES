using lab6_backend.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests
{
    public static class TestData
    {
        public static BalanceRequest SimpleRequest()
        {
            return new BalanceRequest
            {
                Flows = new List<FlowDto>
            {
                new() { Id = "F1", From = "A", To = "B", Value = 10.005, Tolerance = 0.200, Min = 0, Max = 10000 },
                new() { Id = "F2", From = "B", To = "OUT", Value = 3.033, Tolerance = 0.121, Min = 0, Max = 10000 },
                new() { Id = "F3", From = "B", To = "C", Value = 6.831, Tolerance = 0.683, Min = 0, Max = 10000 },
                new() { Id = "F4", From = "C", To = "OUT", Value = 1.985, Tolerance = 0.040, Min = 0, Max = 10000 },
                new() { Id = "F5", From = "C", To = "D", Value = 5.093, Tolerance = 0.102, Min = 0, Max = 10000 },
                new() { Id = "F6", From = "D", To = "OUT", Value = 4.057, Tolerance = 0.081, Min = 0, Max = 10000 },
                new() { Id = "F7", From = "D", To = "OUT", Value = 0.991, Tolerance = 0.020, Min = 0, Max = 10000 }
            },
                BalanceNodes = new List<string> { "B", "C", "D" }
            };
        }

        public static BalanceRequest RequestWithImpossibleBounds()
        {
            return new BalanceRequest
            {
                Flows = new List<FlowDto>
            {
                new() { Id = "F1", From = "A", To = "B", Value = 10, Tolerance = 0.1, Min = 0, Max = 1 },
                new() { Id = "F2", From = "B", To = "OUT", Value = 3, Tolerance = 0.1, Min = 0, Max = 1 },
                new() { Id = "F3", From = "B", To = "OUT", Value = 6, Tolerance = 0.1, Min = 0, Max = 1 }
            },
                BalanceNodes = new List<string> { "B" }
            };
        }

        public static BalanceRequest RequestWithNoBalanceNodes()
        {
            return new BalanceRequest
            {
                Flows = new List<FlowDto>
            {
                new() { Id = "F1", From = "A", To = "B", Value = 10, Tolerance = 0.2, Min = 0, Max = 10000 }
            },
                BalanceNodes = new List<string>()
            };
        }
    }
}
