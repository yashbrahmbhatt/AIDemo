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
    public class ZeroAmountTest : CodedWorkflow
    {
        [TestCase]
        public void TestZeroAmount()
        {
            // Test Case: Zero amount should generate critical error
            // Purpose: Verify that invoices with zero amount are rejected
            // Expected Result: Critical error for TotalAmount field

            // Arrange
            Log("Starting Zero Amount Test", LogLevel.Info);
            var invoice = TestHelpers.CreateInvoiceWithInvalidAmount(TestHelpers.BoundaryValues.ZeroAmount);

            // Act
            Log($"Validating invoice with zero amount: ${invoice.TotalAmount}", LogLevel.Info);
            var result = workflows.InvoiceValidationWorkflow(invoice);

            // Assert
            testing.VerifyExpression(
                TestHelpers.HasExpectedError(result, "TotalAmount", ValidationSeverity.Critical),
                "Zero amount should generate critical error"
            );

            testing.VerifyExpression(
                !result.IsValid,
                "Invoice with zero amount should fail validation"
            );

            Log($"Test completed. Zero amount correctly rejected: {!result.IsValid}", LogLevel.Info);
        }
    }
}