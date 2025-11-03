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
    public class ValidVendorInformationTest : CodedWorkflow
    {
        [TestCase]
        public void TestValidVendorInformation()
        {
            // Test Case: Valid vendor information should pass validation
            // Purpose: Verify that approved vendors with correct information are accepted
            // Expected Result: No critical errors for vendor-related fields

            // Arrange
            Log("Starting Valid Vendor Information Test", LogLevel.Info);
            var invoice = TestHelpers.CreateValidInvoice();

            // Act
            Log($"Validating invoice with vendor: {invoice.Vendor.VendorName}", LogLevel.Info);
            var result = workflows.InvoiceValidationWorkflow(invoice);

            // Assert
            testing.VerifyExpression(
                !TestHelpers.HasExpectedError(result, "VendorName", ValidationSeverity.Critical),
                $"Valid vendor name should not generate critical errors. Vendor: {invoice.Vendor.VendorName}"
            );

            testing.VerifyExpression(
                !TestHelpers.HasExpectedError(result, "VendorID", ValidationSeverity.Critical),
                $"Valid vendor ID should not generate critical errors. VendorID: {invoice.Vendor.VendorID}"
            );

            Log($"Test completed. Vendor validation passed successfully", LogLevel.Info);
        }
    }
}