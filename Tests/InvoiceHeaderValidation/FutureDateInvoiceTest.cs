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
    public class FutureDateInvoiceTest : CodedWorkflow
    {
        [TestCase]
        public void TestFutureDateInvoice()
        {
            // Test Case: Future dated invoice should generate critical error
            // Purpose: Verify that invoices dated more than 1 day in future are rejected
            // Expected Result: Critical error for InvoiceDate field

            // Arrange
            Log("Starting Future Date Invoice Test", LogLevel.Info);
            var invoice = TestHelpers.CreateFutureDatedInvoice();

            // Act
            Log($"Validating invoice with future date: {invoice.InvoiceDate}", LogLevel.Info);
            var result = workflows.InvoiceValidationWorkflow(invoice);

            // Assert
            testing.VerifyExpression(
                TestHelpers.HasExpectedError(result, "InvoiceDate", ValidationSeverity.Critical),
                "Future dated invoice should generate critical error"
            );

            testing.VerifyExpression(
                !result.IsValid,
                "Invoice with future date should fail validation"
            );

            Log($"Test completed. Validation correctly failed: {!result.IsValid}", LogLevel.Info);
        }
    }
}