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

namespace AIDemo2.Tests.BusinessRules
{
    public class ContractComplianceCheckTest : CodedWorkflow
    {
        [TestCase]
        public void TestContractComplianceCheck()
        {
            // Test Case: Contracted vendor should trigger compliance check
            // Purpose: Verify that invoices from contracted vendors get compliance validation
            // Expected Result: Information message about contract compliance check

            // Arrange
            Log("Starting Contract Compliance Check Test", LogLevel.Info);
            var invoice = TestHelpers.CreateValidInvoice(); // Uses approved vendor

            // Act
            Log($"Validating invoice from contracted vendor: {invoice.Vendor.VendorName}", LogLevel.Info);
            var result = workflows.InvoiceValidationWorkflow(invoice);

            // Assert
            testing.VerifyExpression(
                result.InfoMessages.Exists(msg => msg.Contains("Contract compliance")),
                "Contracted vendor invoice should trigger compliance check"
            );

            Log($"Test completed. Contract compliance check correctly identified", LogLevel.Info);
        }
    }
}