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

namespace AIDemo2.Tests.PurchaseOrderMatching
{
    public class InvalidPurchaseOrderFormatTest : CodedWorkflow
    {
        [TestCase]
        public void TestInvalidPurchaseOrderFormat()
        {
            // Test Case: Invalid PO format should generate critical error
            // Purpose: Verify that PO numbers must be 6-20 alphanumeric characters
            // Expected Result: Critical error for PurchaseOrderNumber field

            // Arrange
            Log("Starting Invalid Purchase Order Format Test", LogLevel.Info);
            var invoice = TestHelpers.CreateInvoiceWithInvalidPO();

            // Act
            Log($"Validating invoice with invalid PO format: {invoice.PurchaseOrderNumber}", LogLevel.Info);
            var result = workflows.InvoiceValidationWorkflow(invoice);

            // Assert
            testing.VerifyExpression(
                TestHelpers.HasExpectedError(result, "PurchaseOrderNumber", ValidationSeverity.Critical),
                "Invalid PO format should generate critical error"
            );

            testing.VerifyExpression(
                !result.IsValid,
                "Invoice with invalid PO format should fail validation"
            );

            Log($"Test completed. Invalid PO format correctly rejected: {!result.IsValid}", LogLevel.Info);
        }
    }
}