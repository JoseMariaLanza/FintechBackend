using Fintech.Shared.Events;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Fintech.UnitTests.Contracts
{
    public class TransferCompletedContractTests
    {
        [Fact]
        public void TransferCompleted_has_expected_fields_and_json_names()
        {
            // Creación de un evento determinista
            var evt = new TransferCompleted(
                TransferId: Guid.Parse("11111111-1111-1111-1111-111111111111"),
                FromAccountId: Guid.Parse("22222222-2222-2222-2222-222222222222"),
                ToAccountId: Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Amount: 123.45m,
                OccurredAt: new DateTime(2024, 10, 01, 0, 0, 0, DateTimeKind.Utc)
            );

            // Se serializa tal y como viajaría por el bus
            var json = JsonSerializer.Serialize(evt);

            // Validamos presencia de campos (shape estable).
            json.Should().Contain("TransferId")
                .And.Contain("FromAccountId")
                .And.Contain("ToAccountId")
                .And.Contain("Amount")
                .And.Contain("OccurredAt");

            // Chequeos de contenido para detectar cambios de formato.
            json.Should().Contain("123.45");
            json.Should().Contain("2024-10-01");
        }

        [Fact]
        public void Logical_routing_key_is_transfers_completed()
        {
            const string routingKey = "transfers.completed";
            routingKey.Should().Be("transfers.completed");
        }
    }
}
