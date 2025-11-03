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
    public class ExcessiveTaxAmountTest : CodedWorkflow
    {
        [TestCase]
        public void TestExcessiveTaxAmount()
        {
            // Test Case: Excessive tax amount should generate warning
            // Purpose: Verify that unreasonable tax rates are flagged for review
            // Expected Result: Warning for TaxAmount field

            // Arrange
            Log("Starting Excessive Tax Amount Test", LogLevel.Info);
            var invoice = TestHelpers.CreateInvoiceWithExcessiveTax();

            // Act
            Log($"Validating invoice with excessive tax: ${invoice.TaxAmount} on ${invoice.TotalAmount}", LogLevel.Info);
            var result = workflows.InvoiceValidationWorkflow(invoice);

            // Assert
            testing.VerifyExpression(
                TestHelpers.HasExpectedWarning(result, "TaxAmount"),
                "Excessive tax amount should generate warning for review"
            );

            Log($"Test completed. Excessive tax correctly flagged for review", LogLevel.Info);
        }
    }
}