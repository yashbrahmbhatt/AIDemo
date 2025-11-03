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

namespace AIDemo2.Tests.ApprovalWorkflow
{
    public class NewVendorApprovalTest : CodedWorkflow
    {
        [TestCase]
        public void TestNewVendorApproval()
        {
            // Test Case: New vendor invoice should require Procurement Team approval
            // Purpose: Verify that invoices from unknown vendors get additional approval requirements
            // Expected Result: Additional approval requirement for Procurement Team

            // Arrange
            Log("Starting New Vendor Approval Test", LogLevel.Info);
            var invoice = TestHelpers.CreateInvoiceWithUnknownVendor();

            // Act
            Log($"Validating invoice from new vendor: {invoice.Vendor.VendorName}", LogLevel.Info);
            var result = workflows.InvoiceValidationWorkflow(invoice);

            // Assert
            testing.VerifyExpression(
                result.InfoMessages.Exists(msg => msg.Contains("Procurement Team")),
                "New vendor invoice should require Procurement Team approval"
            );

            Log($"Test completed. New vendor approval requirement correctly identified", LogLevel.Info);
        }
    }
}