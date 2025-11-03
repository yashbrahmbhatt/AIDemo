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
    public class ValidAmountRangeTest : CodedWorkflow
    {
        [TestCase]
        public void TestValidAmountRange()
        {
            // Test Case: Valid amount within acceptable range should pass validation
            // Purpose: Verify that amounts between $0.01 and $1,000,000 are accepted
            // Expected Result: No critical errors for TotalAmount field

            // Arrange
            Log("Starting Valid Amount Range Test", LogLevel.Info);
            var invoice = TestHelpers.CreateValidInvoice();
            invoice.TotalAmount = 15000.75m; // Valid amount
            invoice.TaxAmount = 1200.06m; // Adjust tax accordingly

            // Act
            Log($"Validating invoice with amount: ${invoice.TotalAmount}", LogLevel.Info);
            var result = workflows.InvoiceValidationWorkflow(invoice);

            // Assert
            testing.VerifyExpression(
                !TestHelpers.HasExpectedError(result, "TotalAmount", ValidationSeverity.Critical),
                $"Valid amount should not generate critical errors. Amount: ${invoice.TotalAmount}"
            );

            Log($"Test completed. Amount validation passed successfully", LogLevel.Info);
        }
    }
}