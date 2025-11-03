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
    public class ValidPurchaseOrderTest : CodedWorkflow
    {
        [TestCase]
        public void TestValidPurchaseOrder()
        {
            // Test Case: Valid purchase order should pass validation
            // Purpose: Verify that existing POs with correct format are accepted
            // Expected Result: No critical errors for PurchaseOrderNumber field

            // Arrange
            Log("Starting Valid Purchase Order Test", LogLevel.Info);
            var invoice = TestHelpers.CreateValidInvoice();
            invoice.PurchaseOrderNumber = TestHelpers.TestPurchaseOrders.ValidPONumber;

            // Act
            Log($"Validating invoice with PO: {invoice.PurchaseOrderNumber}", LogLevel.Info);
            var result = workflows.InvoiceValidationWorkflow(invoice);

            // Assert
            testing.VerifyExpression(
                !TestHelpers.HasExpectedError(result, "PurchaseOrderNumber", ValidationSeverity.Critical),
                $"Valid PO should not generate critical errors. PO: {invoice.PurchaseOrderNumber}"
            );

            Log($"Test completed. PO validation passed successfully", LogLevel.Info);
        }
    }
}