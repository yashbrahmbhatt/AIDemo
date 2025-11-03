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
    public class UnknownVendorTest : CodedWorkflow
    {
        [TestCase]
        public void TestUnknownVendor()
        {
            // Test Case: Unknown vendor should generate warning
            // Purpose: Verify that vendors not in approved list generate warnings for manual review
            // Expected Result: Warning for VendorName field, but not critical error

            // Arrange
            Log("Starting Unknown Vendor Test", LogLevel.Info);
            var invoice = TestHelpers.CreateInvoiceWithUnknownVendor();

            // Act
            Log($"Validating invoice with unknown vendor: {invoice.Vendor.VendorName}", LogLevel.Info);
            var result = workflows.InvoiceValidationWorkflow(invoice);

            // Assert
            testing.VerifyExpression(
                TestHelpers.HasExpectedWarning(result, "VendorName"),
                "Unknown vendor should generate warning for manual review"
            );

            testing.VerifyExpression(
                !TestHelpers.HasExpectedError(result, "VendorName", ValidationSeverity.Critical),
                "Unknown vendor should not generate critical error (only warning)"
            );

            Log($"Test completed. Unknown vendor correctly flagged for review", LogLevel.Info);
        }
    }
}