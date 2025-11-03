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
    public class DirectorApprovalTest : CodedWorkflow
    {
        [TestCase]
        public void TestDirectorApproval()
        {
            // Test Case: Invoice over $10,000 should require Director approval
            // Purpose: Verify correct approval routing for high-value invoices
            // Expected Result: Approval level set to Director

            // Arrange
            Log("Starting Director Approval Test", LogLevel.Info);
            var invoice = TestHelpers.CreateHighValueInvoice(25000.00m); // Over $10,000

            // Act
            Log($"Validating invoice requiring Director approval. Amount: ${invoice.TotalAmount}", LogLevel.Info);
            var result = workflows.InvoiceValidationWorkflow(invoice);

            // Assert
            testing.VerifyExpression(
                result.InfoMessages.Exists(msg => msg.Contains("Director")),
                "Invoice over $10,000 should require Director approval"
            );

            Log($"Test completed. High-value approval routing correctly determined", LogLevel.Info);
        }
    }
}