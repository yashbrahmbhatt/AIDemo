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
    public class ExcessiveAmountTest : CodedWorkflow
    {
        [TestCase]
        public void TestExcessiveAmount()
        {
            // Test Case: Amount exceeding maximum limit should generate critical error
            // Purpose: Verify that amounts over $1,000,000 are rejected
            // Expected Result: Critical error for TotalAmount field

            // Arrange
            Log("Starting Excessive Amount Test", LogLevel.Info);
            var invoice = TestHelpers.CreateInvoiceWithInvalidAmount(TestHelpers.BoundaryValues.ExcessiveAmount);

            // Act
            Log($"Validating invoice with excessive amount: ${invoice.TotalAmount}", LogLevel.Info);
            var result = workflows.InvoiceValidationWorkflow(invoice);

            // Assert
            testing.VerifyExpression(
                TestHelpers.HasExpectedError(result, "TotalAmount", ValidationSeverity.Critical),
                "Excessive amount should generate critical error"
            );

            testing.VerifyExpression(
                !result.IsValid,
                "Invoice with excessive amount should fail validation"
            );

            Log($"Test completed. Excessive amount correctly rejected: {!result.IsValid}", LogLevel.Info);
        }
    }
}