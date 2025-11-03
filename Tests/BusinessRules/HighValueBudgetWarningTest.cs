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
    public class HighValueBudgetWarningTest : CodedWorkflow
    {
        [TestCase]
        public void TestHighValueBudgetWarning()
        {
            // Test Case: High-value invoice should generate budget availability warning
            // Purpose: Verify that invoices over $50,000 are flagged for budget confirmation
            // Expected Result: Warning for budget availability check

            // Arrange
            Log("Starting High Value Budget Warning Test", LogLevel.Info);
            var invoice = TestHelpers.CreateHighValueInvoice(75000.00m); // Over $50,000

            // Act
            Log($"Validating high-value invoice for budget warning. Amount: ${invoice.TotalAmount}", LogLevel.Info);
            var result = workflows.InvoiceValidationWorkflow(invoice);

            // Assert
            testing.VerifyExpression(
                TestHelpers.HasExpectedWarning(result, "TotalAmount"),
                "High-value invoice should generate budget availability warning"
            );

            Log($"Test completed. Budget warning correctly generated for high-value invoice", LogLevel.Info);
        }
    }
}