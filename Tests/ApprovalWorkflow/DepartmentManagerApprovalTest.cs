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
    public class DepartmentManagerApprovalTest : CodedWorkflow
    {
        [TestCase]
        public void TestDepartmentManagerApproval()
        {
            // Test Case: Invoice under $1,000 should require Department Manager approval
            // Purpose: Verify correct approval routing for low-value invoices
            // Expected Result: Approval level set to Department Manager

            // Arrange
            Log("Starting Department Manager Approval Test", LogLevel.Info);
            var invoice = TestHelpers.CreateValidInvoice();
            invoice.TotalAmount = 750.00m; // Under $1,000
            invoice.TaxAmount = 60.00m; // Adjust tax accordingly

            // Act
            Log($"Validating invoice requiring Department Manager approval. Amount: ${invoice.TotalAmount}", LogLevel.Info);
            var result = workflows.InvoiceValidationWorkflow(invoice);

            // Assert
            testing.VerifyExpression(
                result.InfoMessages.Exists(msg => msg.Contains("Department Manager")),
                "Invoice under $1,000 should require Department Manager approval"
            );

            Log($"Test completed. Approval routing correctly determined", LogLevel.Info);
        }
    }
}