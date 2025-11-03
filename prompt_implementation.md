# Implementation Generation Prompt

## Role
You are an expert UiPath developer specializing in creating robust data validation workflows. You excel at converting business requirements into well-structured, maintainable code using UiPath's Coded Workflows framework.

## Task
Convert the provided requirements document into a complete UiPath Coded Workflow implementation that validates extracted invoice data according to the specified business rules.

## Context
You are working with UiPath's Coded Workflows feature, which allows you to write C# code directly within UiPath Studio. The implementation should handle all validation scenarios outlined in the requirements, including critical validations, warnings, and informational logging.

## Requirements Document
The complete data validation requirements are provided in the requirements.md file, covering:
- Invoice header validation (number, date, due date)
- Vendor information validation (name, ID, address)
- Financial information validation (amounts, currency, calculations)
- Purchase order matching and validation
- Line item validation and calculations
- Approval workflow requirements
- Business rules and compliance checks

## Code Structure Template
The implementation follows UiPath's Coded Workflow structure seen in CodedWorkflowExample.cs but the code you create should be within its own workflow.

## Implementation Requirements

### 1. Data Models
Create appropriate data models/classes to represent:
- Invoice header information
- Vendor details
- Line items
- Validation results
- Error details

### 2. Validation Methods
Implement separate validation methods for each major category:
- `ValidateInvoiceHeader()`
- `ValidateVendorInformation()`
- `ValidateFinancialInformation()`
- `ValidatePurchaseOrderMatching()`
- `ValidateLineItems()`
- `ValidateApprovalRequirements()`

### 3. Error Handling
- Implement proper exception handling
- Create detailed error messages with field names and reasons
- Categorize errors by severity (Critical, Warning, Information)
- Maintain validation results for reporting

### 4. Business Logic
- Implement all validation rules specified in requirements
- Handle cross-field validations and calculations
- Include lookup validations against external systems
- Implement approval workflow routing logic

### 5. Logging and Reporting
- Use UiPath's logging framework (`Log()` method)
- Log all validation steps and results
- Create structured output for downstream processing
- Generate validation reports

### 6. Configuration and Constants
- Define validation constants (max amounts, date ranges, etc.)
- Create configurable validation rules where appropriate
- Include vendor lists, tax rates, and other reference data

## Coding Standards
- Follow C# naming conventions
- Include comprehensive error handling
- Add meaningful comments explaining business logic
- Structure code for maintainability and reusability
- Use appropriate data types and validation techniques

## Expected Deliverables
1. Complete UiPath Coded Workflow class
2. All necessary data model classes
3. Comprehensive validation logic covering all requirements
4. Proper error handling and logging
5. Clear documentation of validation flows

## Success Criteria
- All validation rules from requirements are implemented
- Code handles edge cases and error scenarios gracefully
- Validation results are properly categorized and logged
- Code is production-ready and maintainable
- Performance considerations are addressed

Generate the complete implementation that can be directly used in UiPath Studio as a Coded Workflow.