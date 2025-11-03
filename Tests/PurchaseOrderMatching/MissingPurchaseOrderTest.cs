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
    public class MissingPurchaseOrderTest : CodedWorkflow
    {
        [TestCase]
        public void TestMissingPurchaseOrder()
        {
            // Test Case: Missing PO for invoice over $500 should generate critical error
            // Purpose: Verify that high-value invoices require PO numbers
            // Expected Result: Critical error for PurchaseOrderNumber field

            // Arrange
            Log("Starting Missing Purchase Order Test", LogLevel.Info);
            var invoice = TestHelpers.CreateInvoiceWithoutPO(750.00m); // Over $500 threshold

            // Act
            Log($"Validating invoice over $500 without PO. Amount: ${invoice.TotalAmount}", LogLevel.Info);
            var result = workflows.InvoiceValidationWorkflow(invoice);

            // Assert
            testing.VerifyExpression(
                TestHelpers.HasExpectedError(result, "PurchaseOrderNumber", ValidationSeverity.Critical),
                "Invoice over $500 without PO should generate critical error"
            );

            testing.VerifyExpression(
                !result.IsValid,
                "Invoice over $500 without PO should fail validation"
            );

            Log($"Test completed. Missing PO correctly rejected: {!result.IsValid}", LogLevel.Info);
        }
    }
}