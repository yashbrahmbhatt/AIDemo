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
    public class ValidInvoiceNumberTest : CodedWorkflow
    {
        [TestCase]
        public void TestValidInvoiceNumber()
        {
            // Test Case: Valid invoice number should pass validation
            // Purpose: Verify that properly formatted invoice numbers are accepted
            // Expected Result: No critical errors for InvoiceNumber field

            // Arrange
            Log("Starting Valid Invoice Number Test", LogLevel.Info);
            var invoice = TestHelpers.CreateValidInvoice();

            // Act
            Log($"Validating invoice with number: {invoice.InvoiceNumber}", LogLevel.Info);
            var result = workflows.InvoiceValidationWorkflow(invoice);

            // Assert
            testing.VerifyExpression(
                !TestHelpers.HasExpectedError(result, "InvoiceNumber", ValidationSeverity.Critical),
                $"Valid invoice number should not generate critical errors. Invoice: {invoice.InvoiceNumber}"
            );

            Log($"Test completed. Validation passed: {result.IsValid}", LogLevel.Info);
        }
    }
}