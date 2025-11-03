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
    public class InvalidInvoiceNumberFormatTest : CodedWorkflow
    {
        [TestCase]
        public void TestInvalidInvoiceNumberFormat()
        {
            // Test Case: Invoice number with invalid characters should generate critical error
            // Purpose: Verify that invoice numbers with special characters (except - and _) are rejected
            // Expected Result: Critical error for InvoiceNumber field

            // Arrange
            Log("Starting Invalid Invoice Number Format Test", LogLevel.Info);
            var invoice = TestHelpers.CreateInvoiceWithInvalidNumber("INV@2024#001"); // Contains @ and #

            // Act
            Log($"Validating invoice with invalid characters: {invoice.InvoiceNumber}", LogLevel.Info);
            var result = workflows.InvoiceValidationWorkflow(invoice);

            // Assert
            testing.VerifyExpression(
                TestHelpers.HasExpectedError(result, "InvoiceNumber", ValidationSeverity.Critical),
                "Invoice number with invalid characters should generate critical error"
            );

            testing.VerifyExpression(
                !result.IsValid,
                "Invoice with invalid invoice number format should fail validation"
            );

            Log($"Test completed. Validation correctly failed: {!result.IsValid}", LogLevel.Info);
        }
    }
}