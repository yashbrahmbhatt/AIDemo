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

namespace AIDemo2.Tests.VendorInformation
{
    public class MissingVendorInformationTest : CodedWorkflow
    {
        [TestCase]
        public void TestMissingVendorInformation()
        {
            // Test Case: Missing vendor information should generate critical error
            // Purpose: Verify that invoices without vendor information are rejected
            // Expected Result: Critical error for Vendor field

            // Arrange
            Log("Starting Missing Vendor Information Test", LogLevel.Info);
            var invoice = TestHelpers.CreateValidInvoice();
            invoice.Vendor = null; // Remove vendor information

            // Act
            Log("Validating invoice with missing vendor information", LogLevel.Info);
            var result = workflows.InvoiceValidationWorkflow(invoice);

            // Assert
            testing.VerifyExpression(
                TestHelpers.HasExpectedError(result, "Vendor", ValidationSeverity.Critical),
                "Missing vendor information should generate critical error"
            );

            testing.VerifyExpression(
                !result.IsValid,
                "Invoice with missing vendor information should fail validation"
            );

            Log($"Test completed. Missing vendor correctly rejected: {!result.IsValid}", LogLevel.Info);
        }
    }
}