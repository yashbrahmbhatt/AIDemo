using System;
using System.Collections.Generic;
using AIDemo2;

namespace AIDemo2.Tests
{
    public static class TestHelpers
    {
        /// <summary>
        /// Creates a valid invoice with all required fields for testing
        /// </summary>
        public static Invoice CreateValidInvoice()
        {
            return new Invoice
            {
                InvoiceNumber = "INV-2024-001",
                InvoiceDate = DateTime.Now.AddDays(-5),
                DueDate = DateTime.Now.AddDays(25),
                TotalAmount = 1500.00m,
                TaxAmount = 120.00m,
                Currency = "USD",
                PurchaseOrderNumber = "PO123456",
                Vendor = CreateValidVendor(),
                LineItems = CreateValidLineItems(),
                ApprovalLevel = "Department Head"
            };
        }

        /// <summary>
        /// Creates a valid vendor information object
        /// </summary>
        public static VendorInfo CreateValidVendor()
        {
            return new VendorInfo
            {
                VendorName = "ACME Corporation",
                VendorID = "VENDOR001",
                VendorAddress = new Address
                {
                    Street = "123 Business Ave",
                    City = "New York",
                    State = "NY",
                    ZipCode = "10001"
                }
            };
        }

        /// <summary>
        /// Creates valid line items for testing
        /// </summary>
        public static List<LineItem> CreateValidLineItems()
        {
            return new List<LineItem>
            {
                new LineItem
                {
                    ItemDescription = "Office Supplies - Premium Paper",
                    Quantity = 10,
                    UnitPrice = 25.50m,
                    ProductCode = "PAPER001",
                    POLineReference = "PO123456-001"
                },
                new LineItem
                {
                    ItemDescription = "Software License - Productivity Suite",
                    Quantity = 5,
                    UnitPrice = 199.00m,
                    ProductCode = "SW001",
                    POLineReference = "PO123456-002"
                }
            };
        }

        /// <summary>
        /// Creates an invoice with invalid invoice number for testing
        /// </summary>
        public static Invoice CreateInvoiceWithInvalidNumber(string invalidNumber)
        {
            var invoice = CreateValidInvoice();
            invoice.InvoiceNumber = invalidNumber;
            return invoice;
        }

        /// <summary>
        /// Creates an invoice with invalid date for testing
        /// </summary>
        public static Invoice CreateInvoiceWithInvalidDate(DateTime? invalidDate)
        {
            var invoice = CreateValidInvoice();
            invoice.InvoiceDate = invalidDate;
            return invoice;
        }

        /// <summary>
        /// Creates an invoice with invalid amount for testing
        /// </summary>
        public static Invoice CreateInvoiceWithInvalidAmount(decimal invalidAmount)
        {
            var invoice = CreateValidInvoice();
            invoice.TotalAmount = invalidAmount;
            return invoice;
        }

        /// <summary>
        /// Creates an invoice with unknown vendor for testing
        /// </summary>
        public static Invoice CreateInvoiceWithUnknownVendor()
        {
            var invoice = CreateValidInvoice();
            invoice.Vendor.VendorName = "Unknown Vendor Inc";
            invoice.Vendor.VendorID = "UNKNOWN001";
            return invoice;
        }

        /// <summary>
        /// Creates an invoice without purchase order for testing
        /// </summary>
        public static Invoice CreateInvoiceWithoutPO(decimal amount)
        {
            var invoice = CreateValidInvoice();
            invoice.TotalAmount = amount;
            invoice.PurchaseOrderNumber = null;
            return invoice;
        }

        /// <summary>
        /// Creates an invoice with excessive amount for testing
        /// </summary>
        public static Invoice CreateHighValueInvoice(decimal amount)
        {
            var invoice = CreateValidInvoice();
            invoice.TotalAmount = amount;
            
            // Adjust line items to match total
            invoice.LineItems = new List<LineItem>
            {
                new LineItem
                {
                    ItemDescription = "High-Value Equipment Purchase",
                    Quantity = 1,
                    UnitPrice = amount - invoice.TaxAmount,
                    ProductCode = "EQUIP001",
                    POLineReference = "PO123456-001"
                }
            };
            return invoice;
        }

        /// <summary>
        /// Creates an invoice with invalid line items for testing
        /// </summary>
        public static Invoice CreateInvoiceWithInvalidLineItems()
        {
            var invoice = CreateValidInvoice();
            invoice.LineItems = new List<LineItem>
            {
                new LineItem
                {
                    ItemDescription = "Item", // Generic description
                    Quantity = -1, // Invalid quantity
                    UnitPrice = 0, // Invalid price
                    ProductCode = "",
                    POLineReference = ""
                }
            };
            return invoice;
        }

        /// <summary>
        /// Creates an invoice with future date for testing
        /// </summary>
        public static Invoice CreateFutureDatedInvoice()
        {
            var invoice = CreateValidInvoice();
            invoice.InvoiceDate = DateTime.Now.AddDays(5); // Future date
            return invoice;
        }

        /// <summary>
        /// Creates an invoice with old date for testing
        /// </summary>
        public static Invoice CreateOldDatedInvoice()
        {
            var invoice = CreateValidInvoice();
            invoice.InvoiceDate = DateTime.Now.AddDays(-200); // Too old
            return invoice;
        }

        /// <summary>
        /// Creates an invoice with mismatched total amount
        /// </summary>
        public static Invoice CreateInvoiceWithMismatchedTotal()
        {
            var invoice = CreateValidInvoice();
            invoice.TotalAmount = 5000.00m; // Doesn't match line items + tax
            return invoice;
        }

        /// <summary>
        /// Creates an invoice with excessive tax amount
        /// </summary>
        public static Invoice CreateInvoiceWithExcessiveTax()
        {
            var invoice = CreateValidInvoice();
            invoice.TaxAmount = invoice.TotalAmount * 0.5m; // 50% tax rate
            return invoice;
        }

        /// <summary>
        /// Creates an invoice with invalid currency
        /// </summary>
        public static Invoice CreateInvoiceWithInvalidCurrency()
        {
            var invoice = CreateValidInvoice();
            invoice.Currency = "XYZ"; // Invalid currency code
            return invoice;
        }

        /// <summary>
        /// Creates an invoice with invalid PO number
        /// </summary>
        public static Invoice CreateInvoiceWithInvalidPO()
        {
            var invoice = CreateValidInvoice();
            invoice.PurchaseOrderNumber = "INVALID_PO_123"; // Invalid format
            return invoice;
        }

        /// <summary>
        /// Creates an invoice with blank required fields
        /// </summary>
        public static Invoice CreateInvoiceWithMissingFields()
        {
            return new Invoice
            {
                InvoiceNumber = "", // Missing
                InvoiceDate = null, // Missing
                TotalAmount = 0, // Invalid
                Vendor = null, // Missing
                LineItems = new List<LineItem>() // Empty
            };
        }

        /// <summary>
        /// Validates that a validation result contains expected error
        /// </summary>
        public static bool HasExpectedError(ValidationResult result, string fieldName, ValidationSeverity severity)
        {
            return result.Errors.Exists(e => 
                e.FieldName == fieldName && 
                e.Severity == severity);
        }

        /// <summary>
        /// Validates that a validation result contains expected warning
        /// </summary>
        public static bool HasExpectedWarning(ValidationResult result, string fieldName)
        {
            return result.Warnings.Exists(w => w.FieldName == fieldName);
        }

        /// <summary>
        /// Creates test data for boundary value testing
        /// </summary>
        public static class BoundaryValues
        {
            public static readonly decimal MinValidAmount = 0.01m;
            public static readonly decimal MaxValidAmount = 1000000.00m;
            public static readonly decimal ExcessiveAmount = 1000001.00m;
            public static readonly decimal ZeroAmount = 0.00m;
            public static readonly decimal NegativeAmount = -100.00m;
            
            public static readonly string MinValidInvoiceNumber = "123";
            public static readonly string MaxValidInvoiceNumber = new string('A', 50);
            public static readonly string TooLongInvoiceNumber = new string('A', 51);
            public static readonly string TooShortInvoiceNumber = "12";
            
            public static readonly DateTime FutureDate = DateTime.Now.AddDays(2);
            public static readonly DateTime OldDate = DateTime.Now.AddDays(-181);
            public static readonly DateTime ValidRecentDate = DateTime.Now.AddDays(-30);
        }

        /// <summary>
        /// Creates test vendor data
        /// </summary>
        public static class TestVendors
        {
            public static readonly List<string> ValidVendors = new List<string>
            {
                "ACME Corporation",
                "TechSupply Inc",
                "Office Solutions LLC",
                "Industrial Parts Co"
            };

            public static readonly List<string> InvalidVendors = new List<string>
            {
                "Unknown Vendor",
                "Blocked Vendor Inc",
                "Suspended Company LLC"
            };
        }

        /// <summary>
        /// Creates test purchase order data
        /// </summary>
        public static class TestPurchaseOrders
        {
            public static readonly string ValidPONumber = "PO123456";
            public static readonly string InvalidPONumber = "INVALID_PO";
            public static readonly string NonExistentPO = "PO999999";
            public static readonly string ClosedPONumber = "PO000001";
        }
    }
}