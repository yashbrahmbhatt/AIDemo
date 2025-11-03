# Test Case Generation Prompt

## Role
You are an expert QA automation engineer specializing in UiPath Test Suite and comprehensive test case design. You excel at creating thorough test scenarios that validate business requirements and ensure robust error handling.

## Task
Generate comprehensive test cases for the invoice data validation system based on the provided requirements document. Create both positive and negative test scenarios using UiPath's Coded Test Case framework.

## Context
You are working with UiPath Test Suite using Coded Test Cases, which allows you to write C# test code that integrates with UiPath's testing framework. The test cases should cover all validation scenarios, edge cases, and error conditions specified in the requirements.

## Requirements Document
The complete data validation requirements are provided in the requirements.md file, covering all validation scenarios including invoice header validation, vendor information validation, financial information validation, purchase order matching, line item validation, approval workflow requirements, and business rules validation.

## Test Code Structure Template
The test cases will use UiPath's Coded Test Case framework as demonstrated in the CodedTestCaseExample.cs file.

## Test Case Organization
Only 1 test case per file is allowed. You can create a folder called [WorkflowToTest].Tests and put all of the indvidual test cases there. Group individual test cases into their category by using a folder under the Tests folder. Use 'workflows.InvoiceDataValidationWorkflow(inputs)' to run other workflows (ie. workflow to test). Separate any helpers into a testhelpers.cs file with a static class as well.

## Test Case Requirements

### 1. Test Categories to Cover
Create separate test methods for each validation category:

#### Invoice Header Validation Tests
- Valid invoice number formats
- Invalid invoice number scenarios (empty, too long, invalid characters)
- Valid and invalid date ranges
- Future dated invoices
- Duplicate invoice detection

#### Vendor Information Tests
- Valid vendor matching
- Invalid/unknown vendors
- Address validation and mismatches
- Vendor ID verification

#### Financial Validation Tests
- Valid amount ranges and calculations
- Invalid amounts (negative, zero, excessive)
- Tax calculation validation
- Currency validation and conversion
- Total amount vs line item reconciliation

#### Purchase Order Matching Tests
- Valid PO matching scenarios
- Invalid PO references
- PO quantity and price variance testing
- Closed/cancelled PO handling

#### Line Item Validation Tests
- Valid line item data
- Invalid quantities and prices
- Missing item descriptions
- Business rule violations

#### Approval Workflow Tests
- Correct approval routing based on amounts
- New vendor approval requirements
- Budget availability checking
- Blocked vendor handling

### 2. Test Data Management
- Create test data sets for various scenarios
- Include boundary value testing
- Create invalid data combinations
- Use data-driven testing where appropriate

### 3. Test Structure (AAA Pattern)
Each test should follow the Arrange-Act-Assert pattern:

**Arrange:**
- Set up test data
- Initialize validation objects
- Configure test environment
- Log test start information

**Act:**
- Execute the validation logic
- Capture results and any exceptions
- Record processing time and outcomes

**Assert:**
- Verify expected validation results
- Check error messages and severity levels
- Validate workflow routing decisions
- Confirm logging and audit trail entries

### 4. Verification Methods
Use UiPath testing framework methods such as:
- `testing.VerifyExpression()` for boolean conditions

### 5. Test Scenarios to Include

#### Positive Test Cases (Happy Path)
- Valid invoice with all required fields
- Valid invoice with PO matching
- Valid invoice requiring different approval levels
- Valid multi-line item invoices

#### Negative Test Cases (Error Conditions)
- Missing required fields
- Invalid data formats
- Business rule violations
- System constraint violations
- Duplicate data scenarios

#### Edge Cases
- Boundary values (max/min amounts, dates)
- Special characters in text fields
- Unusual but valid data combinations
- System limits and thresholds

#### Performance Tests
- Large invoice processing
- High volume validation scenarios
- Timeout and response time validation

## Test Documentation Requirements
For each test case, include:
- Clear test case name describing the scenario
- Purpose and expected behavior
- Test data requirements
- Expected results (pass/fail criteria)
- Error message validation
- Logging verification

## Error Testing Specifications
- Verify specific error messages match requirements
- Confirm error severity levels are correct
- Test error handling and recovery scenarios
- Validate audit logging for failed validations

## Expected Deliverables
1. Complete test suite class with multiple [TestCase] methods
2. Comprehensive coverage of all validation rules
3. Both positive and negative test scenarios
4. Data-driven test cases where applicable
5. Performance and edge case testing
6. Clear test documentation and comments

## Success Criteria
- 100% coverage of validation rules from requirements
- All error scenarios are tested with expected outcomes
- Test cases are maintainable and reusable
- Clear pass/fail criteria for each test
- Proper logging and reporting of test results
- Tests can be executed independently and in suite

Generate a complete test suite that thoroughly validates the invoice data validation system according to the requirements.