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

namespace AIDemo2.Tests.BusinessRules
{
    public class TotalAmountCalculationTest : CodedWorkflow
    {
        [TestCase]
        public void TestTotalAmountCalculation()
        {
            // Test Case: Mismatched total amount should generate critical error
            // Purpose: Verify that total amount must match line items plus tax calculation
            // Expected Result: Critical error for TotalAmount field

            // Arrange
            Log("Starting Total Amount Calculation Test", LogLevel.Info);
            var invoice = TestHelpers.CreateInvoiceWithMismatchedTotal();

            // Act
            Log($"Validating invoice with mismatched total. Total: ${invoice.TotalAmount}", LogLevel.Info);
            var result = workflows.InvoiceValidationWorkflow(invoice);

            // Assert
            testing.VerifyExpression(
                TestHelpers.HasExpectedError(result, "TotalAmount", ValidationSeverity.Critical),
                "Mismatched total amount should generate critical error"
            );

            testing.VerifyExpression(
                !result.IsValid,
                "Invoice with calculation error should fail validation"
            );

            Log($"Test completed. Calculation error correctly detected: {!result.IsValid}", LogLevel.Info);
        }
    }
}