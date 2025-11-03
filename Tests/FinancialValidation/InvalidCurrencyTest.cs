using System;
using UiPath.CodedWorkflows;
using UiPath.Core.Activities.Storage;
using UiPath.Orchestrator.Client.Models;
using UiPath.Testing.Activities.TestData;
using UiPath.Testing.Activities.TestDataQueues.Enums;
using UiPath.Testing.Enums;
using UiPath.Testing;
using UiPath.Testing.Activities.Api.Models;
using UiPath.Testing.Activities.Models;
using AIDemo2.Tests;

namespace AIDemo2.Tests.FinancialValidation
{
    public class InvalidCurrencyTest : CodedWorkflow
    {
        [TestCase]
        public void TestInvalidCurrency()
        {
            // Test Case: Invalid currency code should generate warning
            // Purpose: Verify that non-standard currency codes are flagged for review
            // Expected Result: Warning for Currency field

            // Arrange
            Log("Starting Invalid Currency Test", LogLevel.Info);
            var invoice = TestHelpers.CreateInvoiceWithInvalidCurrency();

            // Act
            Log($"Validating invoice with invalid currency: {invoice.Currency}", LogLevel.Info);
            var result = workflows.InvoiceValidationWorkflow(invoice);

            // Assert
            testing.VerifyExpression(
                TestHelpers.HasExpectedWarning(result, "Currency"),
                "Invalid currency code should generate warning for review"
            );

            Log($"Test completed. Invalid currency correctly flagged for review", LogLevel.Info);
        }
    }
}