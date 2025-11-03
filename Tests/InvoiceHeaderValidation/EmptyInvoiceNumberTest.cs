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

namespace AIDemo2.Tests.InvoiceHeaderValidation
{
    public class EmptyInvoiceNumberTest : CodedWorkflow
    {
        [TestCase]
        public void TestEmptyInvoiceNumber()
        {
            // Test Case: Empty invoice number should generate critical error
            // Purpose: Verify that missing invoice numbers are rejected
            // Expected Result: Critical error for InvoiceNumber field

            // Arrange
            Log("Starting Empty Invoice Number Test", LogLevel.Info);
            var invoice = TestHelpers.CreateInvoiceWithInvalidNumber("");

            // Act
            Log("Validating invoice with empty invoice number", LogLevel.Info);
            var result = workflows.InvoiceValidationWorkflow(invoice);

            // Assert
            testing.VerifyExpression(
                TestHelpers.HasExpectedError(result, "InvoiceNumber", ValidationSeverity.Critical),
                "Empty invoice number should generate critical error"
            );

            testing.VerifyExpression(
                !result.IsValid,
                "Invoice with empty invoice number should fail validation"
            );

            Log($"Test completed. Validation correctly failed: {!result.IsValid}", LogLevel.Info);
        }
    }
}