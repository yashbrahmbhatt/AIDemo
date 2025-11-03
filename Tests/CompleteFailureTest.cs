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

namespace AIDemo2.Tests
{
    public class CompleteFailureTest : CodedWorkflow
    {
        [TestCase]
        public void TestCompleteFailure()
        {
            // Test Case: Invoice with multiple critical errors should fail validation
            // Purpose: Verify that invoices with missing required fields are properly rejected
            // Expected Result: Validation fails with multiple critical errors

            // Arrange
            Log("Starting Complete Failure Test", LogLevel.Info);
            var invoice = TestHelpers.CreateInvoiceWithMissingFields();

            // Act
            Log("Validating invoice with multiple missing required fields", LogLevel.Info);
            var result = workflows.InvoiceValidationWorkflow(invoice);

            // Assert - Overall Validation Failure
            testing.VerifyExpression(
                !result.IsValid,
                "Invoice with missing required fields should fail validation"
            );

            // Assert - Multiple Critical Errors
            testing.VerifyExpression(
                result.Errors.FindAll(e => e.Severity == ValidationSeverity.Critical).Count >= 3,
                "Invoice with multiple missing fields should generate multiple critical errors"
            );

            // Assert - Specific Expected Errors
            testing.VerifyExpression(
                TestHelpers.HasExpectedError(result, "InvoiceNumber", ValidationSeverity.Critical),
                "Missing invoice number should generate critical error"
            );

            testing.VerifyExpression(
                TestHelpers.HasExpectedError(result, "InvoiceDate", ValidationSeverity.Critical),
                "Missing invoice date should generate critical error"
            );

            testing.VerifyExpression(
                TestHelpers.HasExpectedError(result, "TotalAmount", ValidationSeverity.Critical),
                "Invalid total amount should generate critical error"
            );

            testing.VerifyExpression(
                TestHelpers.HasExpectedError(result, "Vendor", ValidationSeverity.Critical),
                "Missing vendor information should generate critical error"
            );

            // Log detailed failure analysis
            Log($"=== COMPLETE FAILURE TEST SUMMARY ===", LogLevel.Info);
            Log($"Validation Result: {(result.IsValid ? "PASSED" : "FAILED")} (Expected: FAILED)", LogLevel.Info);
            Log($"Total Critical Errors: {result.Errors.FindAll(e => e.Severity == ValidationSeverity.Critical).Count}", LogLevel.Info);
            Log($"Total Warnings: {result.Warnings.Count}", LogLevel.Info);

            foreach (var error in result.Errors)
            {
                Log($"ERROR [{error.Severity}] {error.FieldName}: {error.ErrorMessage}", LogLevel.Info);
            }

            Log($"Test completed successfully. Invalid invoice properly rejected.", LogLevel.Info);
        }
    }
}