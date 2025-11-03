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
    public class OldDateInvoiceTest : CodedWorkflow
    {
        [TestCase]
        public void TestOldDateInvoice()
        {
            // Test Case: Invoice older than 180 days should generate critical error
            // Purpose: Verify that invoices older than the allowed age limit are rejected
            // Expected Result: Critical error for InvoiceDate field

            // Arrange
            Log("Starting Old Date Invoice Test", LogLevel.Info);
            var invoice = TestHelpers.CreateOldDatedInvoice();

            // Act
            Log($"Validating invoice with old date: {invoice.InvoiceDate}", LogLevel.Info);
            var result = workflows.InvoiceValidationWorkflow(invoice);

            // Assert
            testing.VerifyExpression(
                TestHelpers.HasExpectedError(result, "InvoiceDate", ValidationSeverity.Critical),
                "Invoice older than 180 days should generate critical error"
            );

            testing.VerifyExpression(
                !result.IsValid,
                "Invoice with old date should fail validation"
            );

            Log($"Test completed. Validation correctly failed: {!result.IsValid}", LogLevel.Info);
        }
    }
}