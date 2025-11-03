using UiPath.Core.Activities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using UiPath.CodedWorkflows;
using LogLevel = UiPath.CodedWorkflows.LogLevel;

namespace AIDemo2
{
    // Data Models
    public class Invoice
    {
        public string InvoiceNumber { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public DateTime? DueDate { get; set; }
        public VendorInfo Vendor { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public string Currency { get; set; }
        public string PurchaseOrderNumber { get; set; }
        public List<LineItem> LineItems { get; set; } = new List<LineItem>();
        public string ApprovalLevel { get; set; }
    }

    public class VendorInfo
    {
        public string VendorName { get; set; }
        public string VendorID { get; set; }
        public Address VendorAddress { get; set; }
    }

    public class Address
    {
        public string Street { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
    }

    public class LineItem
    {
        public string ItemDescription { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal => Quantity * UnitPrice;
        public string ProductCode { get; set; }
        public string POLineReference { get; set; }
    }

    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public List<ValidationError> Errors { get; set; } = new List<ValidationError>();
        public List<ValidationWarning> Warnings { get; set; } = new List<ValidationWarning>();
        public List<string> InfoMessages { get; set; } = new List<string>();
    }

    public class ValidationError
    {
        public string FieldName { get; set; }
        public string ErrorMessage { get; set; }
        public ValidationSeverity Severity { get; set; }
    }

    public class ValidationWarning
    {
        public string FieldName { get; set; }
        public string WarningMessage { get; set; }
        public string SuggestedAction { get; set; }
    }

    public enum ValidationSeverity
    {
        Critical,
        Warning,
        Information
    }

    public class PurchaseOrder
    {
        public string PONumber { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal RemainingBalance { get; set; }
        public List<POLineItem> LineItems { get; set; } = new List<POLineItem>();
        public DateTime EarliestDate { get; set; }
    }

    public class POLineItem
    {
        public string ProductCode { get; set; }
        public string Description { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal RemainingQuantity { get; set; }
    }

    public class InvoiceValidationWorkflow : CodedWorkflow
    {
        // Validation Constants
        private const decimal MAX_INVOICE_AMOUNT = 1000000.00m;
        private const decimal MIN_INVOICE_AMOUNT = 0.01m;
        private const int MAX_INVOICE_AGE_DAYS = 180;
        private const int MAX_DUE_DATE_DAYS = 365;
        private const decimal PO_AMOUNT_TOLERANCE = 0.05m; // 5%
        private const decimal PO_PRICE_TOLERANCE = 0.10m; // 10%
        private const decimal PO_QUANTITY_TOLERANCE = 0.05m; // 5%
        private const decimal MAX_TAX_RATE = 0.30m; // 30%

        // Mock data for demonstration - in real implementation, these would come from external systems
        private readonly List<string> ApprovedVendors = new List<string>
        {
            "ACME Corporation", "TechSupply Inc", "Office Solutions LLC", "Industrial Parts Co"
        };

        private readonly Dictionary<string, string> VendorDirectory = new Dictionary<string, string>
        {
            {"ACME Corporation", "VENDOR001"},
            {"TechSupply Inc", "VENDOR002"},
            {"Office Solutions LLC", "VENDOR003"},
            {"Industrial Parts Co", "VENDOR004"}
        };

        private readonly List<string> ValidCurrencies = new List<string>
        {
            "USD", "EUR", "GBP", "CAD", "JPY", "AUD"
        };

        private readonly List<string> USStates = new List<string>
        {
            "AL", "AK", "AZ", "AR", "CA", "CO", "CT", "DE", "FL", "GA",
            "HI", "ID", "IL", "IN", "IA", "KS", "KY", "LA", "ME", "MD",
            "MA", "MI", "MN", "MS", "MO", "MT", "NE", "NV", "NH", "NJ",
            "NM", "NY", "NC", "ND", "OH", "OK", "OR", "PA", "RI", "SC",
            "SD", "TN", "TX", "UT", "VT", "VA", "WA", "WV", "WI", "WY"
        };

        [Workflow]
        public ValidationResult Execute(Invoice invoice)
        {
            var validationResult = new ValidationResult { IsValid = true };

            try
            {
                Log("Starting invoice validation process", LogLevel.Info);
                Log($"Validating invoice: {invoice?.InvoiceNumber ?? "Unknown"}", LogLevel.Info);

                // Perform all validation steps
                ValidateInvoiceHeader(invoice, validationResult);
                ValidateVendorInformation(invoice, validationResult);
                ValidateFinancialInformation(invoice, validationResult);
                ValidatePurchaseOrderMatching(invoice, validationResult);
                ValidateLineItems(invoice, validationResult);
                ValidateApprovalRequirements(invoice, validationResult);
                ValidateBusinessRules(invoice, validationResult);

                // Determine overall validation result
                validationResult.IsValid = !validationResult.Errors.Any(e => e.Severity == ValidationSeverity.Critical);

                // Log final validation status
                LogValidationResults(validationResult);
                
                Log($"Invoice validation completed. Status: {(validationResult.IsValid ? "PASSED" : "FAILED")}", 
                    validationResult.IsValid ? LogLevel.Info : LogLevel.Error);

                return validationResult;
            }
            catch (Exception ex)
            {
                Log($"Critical error during invoice validation: {ex.Message}", LogLevel.Error);
                validationResult.IsValid = false;
                validationResult.Errors.Add(new ValidationError
                {
                    FieldName = "System",
                    ErrorMessage = $"Validation process failed: {ex.Message}",
                    Severity = ValidationSeverity.Critical
                });
                return validationResult;
            }
        }

        private void ValidateInvoiceHeader(Invoice invoice, ValidationResult result)
        {
            Log("Validating invoice header information", LogLevel.Info);

            // Validate Invoice Number
            if (string.IsNullOrWhiteSpace(invoice?.InvoiceNumber))
            {
                AddCriticalError(result, "InvoiceNumber", "Invoice number is required and cannot be empty");
            }
            else
            {
                var invoiceNumber = invoice.InvoiceNumber.Trim();
                
                if (invoiceNumber.Length < 3 || invoiceNumber.Length > 50)
                {
                    AddCriticalError(result, "InvoiceNumber", "Invoice number must be between 3 and 50 characters");
                }
                
                if (!Regex.IsMatch(invoiceNumber, @"^[a-zA-Z0-9_-]+$"))
                {
                    AddCriticalError(result, "InvoiceNumber", "Invoice number can only contain alphanumeric characters, hyphens, and underscores");
                }

                // Check for duplicate invoice (simplified check - in real implementation, query database)
                if (IsDuplicateInvoice(invoiceNumber, invoice.Vendor?.VendorName))
                {
                    AddCriticalError(result, "InvoiceNumber", "Duplicate invoice number detected for this vendor within the last 30 days");
                }
            }

            // Validate Invoice Date
            if (!invoice.InvoiceDate.HasValue)
            {
                AddCriticalError(result, "InvoiceDate", "Invoice date is required");
            }
            else
            {
                var invoiceDate = invoice.InvoiceDate.Value;
                var currentDate = DateTime.Now.Date;
                
                if (invoiceDate.Date > currentDate.AddDays(1))
                {
                    AddCriticalError(result, "InvoiceDate", "Invoice date cannot be more than 1 day in the future");
                }
                
                if (invoiceDate.Date < currentDate.AddDays(-MAX_INVOICE_AGE_DAYS))
                {
                    AddCriticalError(result, "InvoiceDate", $"Invoice date cannot be older than {MAX_INVOICE_AGE_DAYS} days");
                }
            }

            // Validate Due Date
            if (!invoice.DueDate.HasValue)
            {
                AddWarning(result, "DueDate", "Due date is missing", "Using default payment terms (NET 30)");
            }
            else if (invoice.InvoiceDate.HasValue)
            {
                var daysDifference = (invoice.DueDate.Value.Date - invoice.InvoiceDate.Value.Date).Days;
                
                if (daysDifference < 0)
                {
                    AddCriticalError(result, "DueDate", "Due date cannot be before invoice date");
                }
                
                if (daysDifference > MAX_DUE_DATE_DAYS)
                {
                    AddCriticalError(result, "DueDate", $"Due date cannot be more than {MAX_DUE_DATE_DAYS} days from invoice date");
                }
            }

            Log("Invoice header validation completed", LogLevel.Info);
        }

        private void ValidateVendorInformation(Invoice invoice, ValidationResult result)
        {
            Log("Validating vendor information", LogLevel.Info);

            var vendor = invoice?.Vendor;
            if (vendor == null)
            {
                AddCriticalError(result, "Vendor", "Vendor information is required");
                return;
            }

            // Validate Vendor Name
            if (string.IsNullOrWhiteSpace(vendor.VendorName))
            {
                AddCriticalError(result, "VendorName", "Vendor name is required");
            }
            else
            {
                var vendorName = vendor.VendorName.Trim();
                
                if (vendorName.Length < 2 || vendorName.Length > 200)
                {
                    AddCriticalError(result, "VendorName", "Vendor name must be between 2 and 200 characters");
                }

                if (!ApprovedVendors.Any(v => string.Equals(v, vendorName, StringComparison.OrdinalIgnoreCase)))
                {
                    AddWarning(result, "VendorName", "Vendor not found in approved vendor list", "Verify vendor approval status");
                }

                if (Regex.IsMatch(vendorName, @"^[^a-zA-Z]*$"))
                {
                    AddCriticalError(result, "VendorName", "Vendor name cannot contain only special characters or numbers");
                }
            }

            // Validate Vendor ID
            if (!string.IsNullOrWhiteSpace(vendor.VendorName) && ApprovedVendors.Contains(vendor.VendorName))
            {
                if (string.IsNullOrWhiteSpace(vendor.VendorID))
                {
                    AddWarning(result, "VendorID", "Vendor ID is missing for approved vendor", "Lookup vendor ID in system");
                }
                else
                {
                    var expectedVendorID = VendorDirectory.GetValueOrDefault(vendor.VendorName);
                    if (!string.IsNullOrEmpty(expectedVendorID) && vendor.VendorID != expectedVendorID)
                    {
                        AddCriticalError(result, "VendorID", "Vendor ID does not match vendor name in system");
                    }
                }
            }

            // Validate Vendor Address
            ValidateVendorAddress(vendor.VendorAddress, result);

            Log("Vendor information validation completed", LogLevel.Info);
        }

        private void ValidateVendorAddress(Address address, ValidationResult result)
        {
            if (address == null)
            {
                AddWarning(result, "VendorAddress", "Vendor address is missing", "Verify vendor address for payment processing");
                return;
            }

            if (string.IsNullOrWhiteSpace(address.Street) || address.Street.Length < 5 || address.Street.Length > 200)
            {
                AddWarning(result, "VendorAddress.Street", "Street address must be between 5 and 200 characters", "Verify complete street address");
            }

            if (string.IsNullOrWhiteSpace(address.City) || address.City.Length < 2 || address.City.Length > 100)
            {
                AddWarning(result, "VendorAddress.City", "City must be between 2 and 100 characters", "Verify city name");
            }

            if (string.IsNullOrWhiteSpace(address.State))
            {
                AddWarning(result, "VendorAddress.State", "State is required", "Provide valid state code");
            }
            else if (!USStates.Contains(address.State.ToUpper()))
            {
                AddInfo(result, "VendorAddress.State", "Non-US state code detected - international address");
            }

            if (!string.IsNullOrWhiteSpace(address.ZipCode))
            {
                // US ZIP code validation
                if (USStates.Contains(address.State?.ToUpper()) && !Regex.IsMatch(address.ZipCode, @"^\d{5}(-\d{4})?$"))
                {
                    AddWarning(result, "VendorAddress.ZipCode", "Invalid US ZIP code format", "Use 5-digit or 5+4 format");
                }
            }
        }

        private void ValidateFinancialInformation(Invoice invoice, ValidationResult result)
        {
            Log("Validating financial information", LogLevel.Info);

            // Validate Total Amount
            if (invoice.TotalAmount <= 0)
            {
                AddCriticalError(result, "TotalAmount", "Total amount must be greater than zero");
            }
            else
            {
                if (invoice.TotalAmount < MIN_INVOICE_AMOUNT)
                {
                    AddCriticalError(result, "TotalAmount", $"Total amount cannot be less than ${MIN_INVOICE_AMOUNT}");
                }
                
                if (invoice.TotalAmount > MAX_INVOICE_AMOUNT)
                {
                    AddCriticalError(result, "TotalAmount", $"Total amount cannot exceed ${MAX_INVOICE_AMOUNT:N2}");
                }

                // Check decimal precision
                if (GetDecimalPlaces(invoice.TotalAmount) > 2)
                {
                    AddWarning(result, "TotalAmount", "Total amount has more than 2 decimal places", "Round to 2 decimal places");
                }
            }

            // Validate Tax Amount
            if (invoice.TaxAmount < 0)
            {
                AddCriticalError(result, "TaxAmount", "Tax amount cannot be negative");
            }
            else if (invoice.TotalAmount > 0)
            {
                var taxRate = invoice.TaxAmount / (invoice.TotalAmount - invoice.TaxAmount);
                if (taxRate > MAX_TAX_RATE)
                {
                    AddWarning(result, "TaxAmount", $"Tax rate ({taxRate:P1}) exceeds reasonable maximum ({MAX_TAX_RATE:P1})", "Verify tax calculation");
                }
            }

            // Validate Currency
            if (string.IsNullOrWhiteSpace(invoice.Currency))
            {
                AddCriticalError(result, "Currency", "Currency code is required");
            }
            else if (!ValidCurrencies.Contains(invoice.Currency.ToUpper()))
            {
                AddWarning(result, "Currency", "Currency code not in approved list", "Verify currency and exchange rates");
            }

            // Validate line item calculations
            if (invoice.LineItems?.Any() == true)
            {
                var calculatedSubtotal = invoice.LineItems.Sum(li => li.LineTotal);
                var expectedTotal = calculatedSubtotal + invoice.TaxAmount;
                
                if (Math.Abs(expectedTotal - invoice.TotalAmount) > 0.02m) // Allow 2 cent rounding difference
                {
                    AddCriticalError(result, "TotalAmount", $"Total amount (${invoice.TotalAmount:F2}) does not match calculated total (${expectedTotal:F2})");
                }
            }

            Log("Financial information validation completed", LogLevel.Info);
        }

        private void ValidatePurchaseOrderMatching(Invoice invoice, ValidationResult result)
        {
            Log("Validating purchase order matching", LogLevel.Info);

            // Check if PO is required
            bool poRequired = invoice.TotalAmount > 500m;
            
            if (poRequired && string.IsNullOrWhiteSpace(invoice.PurchaseOrderNumber))
            {
                AddCriticalError(result, "PurchaseOrderNumber", "Purchase order number is required for invoices over $500");
                return;
            }

            if (!string.IsNullOrWhiteSpace(invoice.PurchaseOrderNumber))
            {
                // Validate PO format
                if (!Regex.IsMatch(invoice.PurchaseOrderNumber, @"^[a-zA-Z0-9]{6,20}$"))
                {
                    AddCriticalError(result, "PurchaseOrderNumber", "Purchase order number must be 6-20 alphanumeric characters");
                }

                // Mock PO lookup - in real implementation, query PO system
                var purchaseOrder = GetPurchaseOrder(invoice.PurchaseOrderNumber);
                if (purchaseOrder == null)
                {
                    AddCriticalError(result, "PurchaseOrderNumber", "Purchase order not found in system");
                }
                else
                {
                    ValidatePOStatus(purchaseOrder, result);
                    ValidatePOAmountMatch(invoice, purchaseOrder, result);
                    ValidatePOLineItems(invoice, purchaseOrder, result);
                    
                    // Validate invoice date against PO
                    if (invoice.InvoiceDate.HasValue && invoice.InvoiceDate.Value.Date < purchaseOrder.EarliestDate.Date)
                    {
                        AddWarning(result, "InvoiceDate", "Invoice date is before earliest PO date", "Verify invoice timing");
                    }
                }
            }

            Log("Purchase order validation completed", LogLevel.Info);
        }

        private void ValidateLineItems(Invoice invoice, ValidationResult result)
        {
            Log("Validating line items", LogLevel.Info);

            if (invoice.LineItems == null || !invoice.LineItems.Any())
            {
                AddWarning(result, "LineItems", "No line items found", "Add detailed line item information");
                return;
            }

            for (int i = 0; i < invoice.LineItems.Count; i++)
            {
                var lineItem = invoice.LineItems[i];
                var fieldPrefix = $"LineItems[{i}]";

                // Validate Item Description
                if (string.IsNullOrWhiteSpace(lineItem.ItemDescription))
                {
                    AddCriticalError(result, $"{fieldPrefix}.ItemDescription", "Item description is required");
                }
                else
                {
                    var description = lineItem.ItemDescription.Trim();
                    if (description.Length < 3 || description.Length > 500)
                    {
                        AddWarning(result, $"{fieldPrefix}.ItemDescription", "Item description should be between 3 and 500 characters", "Provide detailed description");
                    }

                    var genericTerms = new[] { "item", "product", "service", "misc", "miscellaneous" };
                    if (genericTerms.Any(term => string.Equals(description, term, StringComparison.OrdinalIgnoreCase)))
                    {
                        AddWarning(result, $"{fieldPrefix}.ItemDescription", "Item description is too generic", "Provide specific business description");
                    }
                }

                // Validate Quantity
                if (lineItem.Quantity <= 0)
                {
                    AddCriticalError(result, $"{fieldPrefix}.Quantity", "Quantity must be greater than zero");
                }
                else
                {
                    if (lineItem.Quantity > 10000)
                    {
                        AddWarning(result, $"{fieldPrefix}.Quantity", "Unusually high quantity detected", "Verify quantity is correct");
                    }

                    if (GetDecimalPlaces(lineItem.Quantity) > 3)
                    {
                        AddWarning(result, $"{fieldPrefix}.Quantity", "Quantity has more than 3 decimal places", "Round to appropriate precision");
                    }
                }

                // Validate Unit Price
                if (lineItem.UnitPrice <= 0)
                {
                    AddCriticalError(result, $"{fieldPrefix}.UnitPrice", "Unit price must be greater than zero");
                }
                else
                {
                    if (GetDecimalPlaces(lineItem.UnitPrice) > 4)
                    {
                        AddWarning(result, $"{fieldPrefix}.UnitPrice", "Unit price has more than 4 decimal places", "Round to appropriate precision");
                    }

                    // Basic reasonableness check
                    if (lineItem.UnitPrice > 100000m)
                    {
                        AddWarning(result, $"{fieldPrefix}.UnitPrice", "Unusually high unit price detected", "Verify price is correct");
                    }
                }

                // Validate line total calculation
                var calculatedTotal = lineItem.Quantity * lineItem.UnitPrice;
                if (Math.Abs(calculatedTotal - lineItem.LineTotal) > 0.01m)
                {
                    AddCriticalError(result, $"{fieldPrefix}.LineTotal", $"Line total calculation error: expected ${calculatedTotal:F2}, got ${lineItem.LineTotal:F2}");
                }
            }

            Log($"Line items validation completed for {invoice.LineItems.Count} items", LogLevel.Info);
        }

        private void ValidateApprovalRequirements(Invoice invoice, ValidationResult result)
        {
            Log("Validating approval requirements", LogLevel.Info);

            string requiredApprovalLevel;
            
            // Determine required approval level based on amount
            if (invoice.TotalAmount < 1000m)
            {
                requiredApprovalLevel = "Department Manager";
            }
            else if (invoice.TotalAmount <= 10000m)
            {
                requiredApprovalLevel = "Department Head";
            }
            else
            {
                requiredApprovalLevel = "Director";
            }

            // Check for special approval requirements
            var specialApprovals = new List<string>();
            
            if (invoice.TotalAmount > 5000m && IsCapitalExpense(invoice))
            {
                specialApprovals.Add("Finance Team");
            }

            if (IsNewVendor(invoice.Vendor?.VendorName))
            {
                specialApprovals.Add("Procurement Team");
            }

            // Set approval routing information
            result.InfoMessages.Add($"Required approval level: {requiredApprovalLevel}");
            
            if (specialApprovals.Any())
            {
                result.InfoMessages.Add($"Additional approvals required: {string.Join(", ", specialApprovals)}");
            }

            Log($"Approval requirements determined: {requiredApprovalLevel}", LogLevel.Info);
        }

        private void ValidateBusinessRules(Invoice invoice, ValidationResult result)
        {
            Log("Validating business rules", LogLevel.Info);

            // Check if vendor is blocked
            if (IsVendorBlocked(invoice.Vendor?.VendorName))
            {
                AddCriticalError(result, "Vendor", "Vendor is currently blocked or suspended");
            }

            // Validate GL codes (simplified - would integrate with accounting system)
            // This is a placeholder for GL code validation
            result.InfoMessages.Add("GL code validation required - route to accounting for code assignment");

            // Check budget availability (simplified)
            if (invoice.TotalAmount > 50000m)
            {
                AddWarning(result, "TotalAmount", "High-value invoice requires budget availability confirmation", "Verify budget allocation before processing");
            }

            // Contract compliance checks
            if (!string.IsNullOrWhiteSpace(invoice.Vendor?.VendorName) && HasActiveContract(invoice.Vendor.VendorName))
            {
                result.InfoMessages.Add("Contract compliance check required for contracted vendor");
            }

            Log("Business rules validation completed", LogLevel.Info);
        }

        #region Helper Methods

        private void AddCriticalError(ValidationResult result, string fieldName, string message)
        {
            result.Errors.Add(new ValidationError
            {
                FieldName = fieldName,
                ErrorMessage = message,
                Severity = ValidationSeverity.Critical
            });
            Log($"CRITICAL ERROR - {fieldName}: {message}", LogLevel.Error);
        }

        private void AddWarning(ValidationResult result, string fieldName, string message, string suggestedAction)
        {
            result.Warnings.Add(new ValidationWarning
            {
                FieldName = fieldName,
                WarningMessage = message,
                SuggestedAction = suggestedAction
            });
            Log($"WARNING - {fieldName}: {message}", LogLevel.Warn);
        }

        private void AddInfo(ValidationResult result, string fieldName, string message)
        {
            result.InfoMessages.Add($"{fieldName}: {message}");
            Log($"INFO - {fieldName}: {message}", LogLevel.Info);
        }

        private int GetDecimalPlaces(decimal value)
        {
            var text = value.ToString(CultureInfo.InvariantCulture);
            var index = text.IndexOf('.');
            return index == -1 ? 0 : text.Length - index - 1;
        }

        private bool IsDuplicateInvoice(string invoiceNumber, string vendorName)
        {
            // Mock implementation - in real system, query database for duplicates within 30 days
            return false;
        }

        private PurchaseOrder GetPurchaseOrder(string poNumber)
        {
            // Mock implementation - in real system, query PO database
            if (poNumber == "PO123456")
            {
                return new PurchaseOrder
                {
                    PONumber = poNumber,
                    Status = "Open",
                    TotalAmount = 5000m,
                    RemainingBalance = 3000m,
                    EarliestDate = DateTime.Now.AddDays(-30),
                    LineItems = new List<POLineItem>()
                };
            }
            return null;
        }

        private void ValidatePOStatus(PurchaseOrder po, ValidationResult result)
        {
            var validStatuses = new[] { "Open", "Partially Received" };
            if (!validStatuses.Contains(po.Status))
            {
                AddCriticalError(result, "PurchaseOrderNumber", $"Purchase order status '{po.Status}' is not valid for invoicing");
            }
        }

        private void ValidatePOAmountMatch(Invoice invoice, PurchaseOrder po, ValidationResult result)
        {
            var tolerance = po.TotalAmount * PO_AMOUNT_TOLERANCE;
            if (Math.Abs(invoice.TotalAmount - po.TotalAmount) > tolerance)
            {
                AddWarning(result, "TotalAmount", $"Invoice amount varies from PO amount by more than {PO_AMOUNT_TOLERANCE:P0}", "Verify amount or obtain approval for variance");
            }

            if (invoice.TotalAmount > po.RemainingBalance)
            {
                AddCriticalError(result, "TotalAmount", "Invoice amount exceeds remaining PO balance");
            }
        }

        private void ValidatePOLineItems(Invoice invoice, PurchaseOrder po, ValidationResult result)
        {
            // Simplified PO line matching - in real implementation, would do detailed matching
            if (invoice.LineItems?.Any() == true && po.LineItems?.Any() == true)
            {
                foreach (var invoiceLine in invoice.LineItems)
                {
                    var matchingPOLine = po.LineItems.FirstOrDefault(pol => pol.ProductCode == invoiceLine.ProductCode);
                    if (matchingPOLine != null)
                    {
                        // Check quantity tolerance
                        if (invoiceLine.Quantity > matchingPOLine.RemainingQuantity * (1 + PO_QUANTITY_TOLERANCE))
                        {
                            AddWarning(result, "LineItems", "Invoice quantity exceeds remaining PO quantity", "Verify quantity or split invoice");
                        }

                        // Check price tolerance
                        var priceDifference = Math.Abs(invoiceLine.UnitPrice - matchingPOLine.UnitPrice) / matchingPOLine.UnitPrice;
                        if (priceDifference > PO_PRICE_TOLERANCE)
                        {
                            AddWarning(result, "LineItems", "Unit price varies from PO price by more than 10%", "Verify pricing or obtain approval");
                        }
                    }
                    else
                    {
                        AddWarning(result, "LineItems", "Invoice line item not found in PO", "Verify product codes match PO");
                    }
                }
            }
        }

        private bool IsCapitalExpense(Invoice invoice)
        {
            // Simplified logic - in real implementation, would check GL codes or item categories
            return invoice.LineItems?.Any(li => li.ItemDescription?.ToLower().Contains("equipment") == true ||
                                               li.ItemDescription?.ToLower().Contains("software") == true) == true;
        }

        private bool IsNewVendor(string vendorName)
        {
            // Mock implementation - in real system, check vendor registration date
            return !ApprovedVendors.Contains(vendorName);
        }

        private bool IsVendorBlocked(string vendorName)
        {
            // Mock implementation - in real system, check vendor status in database
            return false;
        }

        private bool HasActiveContract(string vendorName)
        {
            // Mock implementation - in real system, check contract database
            return ApprovedVendors.Contains(vendorName);
        }

        private void LogValidationResults(ValidationResult result)
        {
            Log($"Validation Summary - Errors: {result.Errors.Count}, Warnings: {result.Warnings.Count}, Info: {result.InfoMessages.Count}", LogLevel.Info);
            
            foreach (var error in result.Errors)
            {
                Log($"ERROR [{error.Severity}] {error.FieldName}: {error.ErrorMessage}", LogLevel.Error);
            }

            foreach (var warning in result.Warnings)
            {
                Log($"WARNING {warning.FieldName}: {warning.WarningMessage} | Action: {warning.SuggestedAction}", LogLevel.Warn);
            }

            foreach (var info in result.InfoMessages)
            {
                Log($"INFO: {info}", LogLevel.Info);
            }
        }

        #endregion
    }
}