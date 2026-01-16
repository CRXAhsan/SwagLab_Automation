SwagLab Automation Framework
This project is a robust, maintainable Selenium WebDriver automation framework in C# for testing the Swag Labs Demo Application. It follows industry best practices, including the Page Object Model (POM), data-driven testing, modular utilities, and comprehensive reporting.

Architecture
SwagLab_Automation/
│
├── Base/                  # Base test class for setup/teardown
│   └── BaseTest.cs
│
├── Pages/                 # Page Object Model classes
│   ├── LoginPage.cs
│   ├── ProductsPage.cs
│   ├── CartPage.cs
│   └── CheckoutPage.cs
│
├── Tests/                 # Test suites
│   ├── LoginTests.cs
│   ├── ProductTests.cs
│   ├── CartTests.cs
│   └── CheckoutTests.cs
│
├── Utilities/             # Utilities for config, reporting, driver, etc.
│   ├── ConfigReader.cs
│   ├── DriverFactory.cs
│   ├── ExtentReportManager.cs
│   ├── ScreenshotHelper.cs
│   └── WaitHelper.cs
│
├── TestData/              # Test data files (JSON)
│   └── LoginData.json
│
└── Reports/               # Test execution reports and screenshots

Key Features

•	Page Object Model (POM):
Each page is represented by a class encapsulating its elements and actions, improving maintainability and reusability.
•	Data-Driven Testing:
Test data is stored in JSON files and loaded dynamically, enabling easy testing with multiple data sets.
•	Utilities:
•	ConfigReader: Reads configuration and test data.
•	DriverFactory: Initializes and manages WebDriver instances.
•	WaitHelper: Provides explicit wait utilities.
•	ScreenshotHelper: Captures screenshots for reporting.
•	ExtentReportManager: Integrates ExtentReports for rich HTML reporting.

•	Reporting:
Generates detailed ExtentReports with:
•	Test summary and details
•	Pass/fail status
•	Screenshots on failure
•	Execution time
•	System info
•	Modular Methods:
Common actions (login, navigation, waits, screenshots) are abstracted for reuse.

Getting Started
Prerequisites
•	Visual Studio 2022
•	.NET Framework 4.7.2
•	Chrome browser
•	NuGet Packages:
•	Selenium.WebDriver
•	Selenium.WebDriver.ChromeDriver
•	Selenium.Support
•	MSTest.TestFramework
•	AventStack.ExtentReports
•	Newtonsoft.Json

Setup
1.	Clone the repository
2.	Restore NuGet packages in Visual Studio.
3.	Update ChromeDriver if needed to match your Chrome version.
4.	Configure test data in TestData/LoginData.json (example below):

  {
    "ValidUser": {
      "Username": "standard_user",
      "Password": "secret_sauce"
    },
    "LockedOutUser": {
      "Username": "locked_out_user",
      "Password": "secret_sauce"
    }
  }

  Running Tests
•	Open the solution in Visual Studio.
•	Build the project.
•	Use the Test Explorer to run all or selected tests.
•	Reports and screenshots will be generated in the Reports/ directory.

Test Coverage
•	Login: Valid/invalid credentials, locked out user, empty fields, special characters, SQL injection, whitespace.
•	Products: Add/remove products, view details, sort, cart badge.
•	Cart: Navigation, checkout, badge count, empty cart.
•	Checkout: Valid/invalid details, missing fields, cancel, error handling.
•	Utilities: Waits, screenshots, reporting, driver management.

Extending the Framework
•	Add new page: Create a new class in Pages/ and implement element locators and actions.
•	Add new test: Create a new class in Tests/ and inherit from BaseTest.
•	Add new data: Update or add JSON files in TestData/.

Reporting
•	After test execution, open the latest HTML file in the Reports/ folder to view the ExtentReport.
•	Screenshots are attached to each test result.
---
Contributing
•	Follow the existing code style and structure.
•	Write modular, reusable methods.
•	Add/maintain test data in JSON files.

License
This project is for educational and demonstration purposes.
