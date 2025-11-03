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
    public class ComprehensiveValidationTest : CodedWorkflow
    {
        [TestCase]
        public void TestComprehensiveValidation()
        {
            // Test Case: Complete end-to-end validation of a perfect invoice
            // Purpose: Verify that a fully compliant invoice passes all validation checks
            // Expected Result: Validation passes with no critical errors

            // Arrange
            Log("Starting Comprehensive Validation Test", LogLevel.Info);
            var invoice = TestHelpers.CreateValidInvoice();

            // Act
            Log($"Performing comprehensive validation of invoice: {invoice.InvoiceNumber}", LogLevel.Info);
            var startTime = DateTime.Now;
            var result = workflows.InvoiceValidationWorkflow(invoice);
            var endTime = DateTime.Now;
            var processingTime = (endTime - startTime).TotalMilliseconds;

            // Assert - Validation Results
            testing.VerifyExpression(
                result.IsValid,
                "Valid invoice should pass comprehensive validation"
            );

            testing.VerifyExpression(
                result.Errors.FindAll(e => e.Severity == ValidationSeverity.Critical).Count == 0,
                "Valid invoice should have no critical errors"
            );

            // Assert - Performance Requirements
            testing.VerifyExpression(
                processingTime < 30000, // 30 seconds
                $"Validation should complete within 30 seconds. Actual: {processingTime}ms"
            );

            // Assert - Required Information Messages
            testing.VerifyExpression(
                result.InfoMessages.Count > 0,
                "Validation should provide informational messages for audit trail"
            );

            testing.VerifyExpression(
                result.InfoMessages.Exists(msg => msg.Contains("approval")),
                "Validation should determine approval requirements"
            );

            // Log comprehensive results
            Log($"=== COMPREHENSIVE VALIDATION SUMMARY ===", LogLevel.Info);
            Log($"Invoice Number: {invoice.InvoiceNumber}", LogLevel.Info);
            Log($"Vendor: {invoice.Vendor.VendorName}", LogLevel.Info);
            Log($"Amount: ${invoice.TotalAmount}", LogLevel.Info);
            Log($"Validation Result: {(result.IsValid ? "PASSED" : "FAILED")}", LogLevel.Info);
            Log($"Processing Time: {processingTime}ms", LogLevel.Info);
            Log($"Critical Errors: {result.Errors.FindAll(e => e.Severity == ValidationSeverity.Critical).Count}", LogLevel.Info);
            Log($"Warnings: {result.Warnings.Count}", LogLevel.Info);
            Log($"Info Messages: {result.InfoMessages.Count}", LogLevel.Info);

            Log($"Test completed successfully. All validation checks passed.", LogLevel.Info);
        }
    }
}