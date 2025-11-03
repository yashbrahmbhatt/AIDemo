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

namespace AIDemo2.Tests.LineItemValidation
{
    public class InvalidLineItemsTest : CodedWorkflow
    {
        [TestCase]
        public void TestInvalidLineItems()
        {
            // Test Case: Invalid line items should generate critical errors
            // Purpose: Verify that line items with invalid data are rejected
            // Expected Result: Critical errors for line item fields with invalid data

            // Arrange
            Log("Starting Invalid Line Items Test", LogLevel.Info);
            var invoice = TestHelpers.CreateInvoiceWithInvalidLineItems();

            // Act
            Log("Validating invoice with invalid line items", LogLevel.Info);
            var result = workflows.InvoiceValidationWorkflow(invoice);

            // Assert
            testing.VerifyExpression(
                TestHelpers.HasExpectedError(result, "LineItems[0].Quantity", ValidationSeverity.Critical),
                "Invalid line item quantity should generate critical error"
            );

            testing.VerifyExpression(
                TestHelpers.HasExpectedError(result, "LineItems[0].UnitPrice", ValidationSeverity.Critical),
                "Invalid line item unit price should generate critical error"
            );

            testing.VerifyExpression(
                !result.IsValid,
                "Invoice with invalid line items should fail validation"
            );

            Log($"Test completed. Invalid line items correctly rejected: {!result.IsValid}", LogLevel.Info);
        }
    }
}