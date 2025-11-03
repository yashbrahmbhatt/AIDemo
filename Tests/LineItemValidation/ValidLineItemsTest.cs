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
    public class ValidLineItemsTest : CodedWorkflow
    {
        [TestCase]
        public void TestValidLineItems()
        {
            // Test Case: Valid line items should pass validation
            // Purpose: Verify that properly structured line items are accepted
            // Expected Result: No critical errors for line item fields

            // Arrange
            Log("Starting Valid Line Items Test", LogLevel.Info);
            var invoice = TestHelpers.CreateValidInvoice();

            // Act
            Log($"Validating invoice with {invoice.LineItems.Count} line items", LogLevel.Info);
            var result = workflows.InvoiceValidationWorkflow(invoice);

            // Assert
            testing.VerifyExpression(
                !TestHelpers.HasExpectedError(result, "LineItems[0].ItemDescription", ValidationSeverity.Critical),
                "Valid line item description should not generate critical errors"
            );

            testing.VerifyExpression(
                !TestHelpers.HasExpectedError(result, "LineItems[0].Quantity", ValidationSeverity.Critical),
                "Valid line item quantity should not generate critical errors"
            );

            testing.VerifyExpression(
                !TestHelpers.HasExpectedError(result, "LineItems[0].UnitPrice", ValidationSeverity.Critical),
                "Valid line item unit price should not generate critical errors"
            );

            Log($"Test completed. Line items validation passed successfully", LogLevel.Info);
        }
    }
}