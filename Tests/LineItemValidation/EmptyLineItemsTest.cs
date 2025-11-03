using System;
using System.Collections.Generic;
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
    public class EmptyLineItemsTest : CodedWorkflow
    {
        [TestCase]
        public void TestEmptyLineItems()
        {
            // Test Case: Empty line items should generate warning
            // Purpose: Verify that invoices without detailed line items are flagged for review
            // Expected Result: Warning for LineItems field

            // Arrange
            Log("Starting Empty Line Items Test", LogLevel.Info);
            var invoice = TestHelpers.CreateValidInvoice();
            invoice.LineItems = new List<LineItem>(); // Empty line items

            // Act
            Log("Validating invoice with empty line items", LogLevel.Info);
            var result = workflows.InvoiceValidationWorkflow(invoice);

            // Assert
            testing.VerifyExpression(
                TestHelpers.HasExpectedWarning(result, "LineItems"),
                "Empty line items should generate warning for review"
            );

            Log($"Test completed. Empty line items correctly flagged for review", LogLevel.Info);
        }
    }
}