# Cloud FinOps Cost Optimiser

A database-backed, layered console application built with **C# (.NET)** and **Microsoft SQL Server** for tracking cloud resource costs, allocating spend to engineering teams via resource tags, enforcing monthly team budgets with threshold alerts, and managing cost-optimisation recommendations.

---

## 1. Overview & Key Functionalities

Cloud bills often grow faster than business value when shared infrastructure costs are unattributed and idle resources remain running. Built for **FinOps Analysts** and **Team Owners**, this application provides:

- **FR1 — Registration & Tagging:** Register cloud accounts, teams, and cloud resources, and assign key-value tags (including `team` ownership tags).
- **FR2 — Daily Cost & Utilisation Tracking:** Record daily cost and average utilisation percentage per resource while preventing duplicate entries for the same resource and date.
- **FR3 — Team Cost Allocation:** Attribute daily resource costs to teams via `team` tags, grouping untagged resources under **Unallocated**.
- **FR4 — Budgets, Forecasting & Alerts:** Define monthly team budgets, compute budget consumption percentage and daily-average month-end spend forecasts, and raise a single alert when a threshold is crossed.
- **FR5 — Optimisation Recommendations:** Generate recommendations for low-utilisation resources (`< 30%` average utilisation) and manage their lifecycle (`Open` -> `Accepted` -> `Applied`, or `Rejected`).
- **Reports (R1–R3) & CSV Import:**
  - **R1:** Month-to-date cost per team (including `Unallocated`).
  - **R2:** Top 10 most expensive resources.
  - **R3:** Savings identified versus savings realised.
  - **Optional Extra:** Bulk import daily cost records from a CSV file.

---

## 2. Technology Stack & Project Structure

| Component | Technology |
| :--- | :--- |
| Language & Runtime | C# / .NET 11.0 (compatible with .NET 8.0+ LTS) |
| Database | Microsoft SQL Server (T-SQL) |
| Data Access | ADO.NET (`Microsoft.Data.SqlClient`) with parameterised queries |
| Unit Testing | NUnit 4 |
| Code Coverage | Coverlet (`coverlet.collector`) & ReportGenerator |

```text
CloudFinOpsCostOptimiser/
├── CloudFinOpsCostOptimiser.slnx
├── README.md
├── database/
│   ├── 01_schema.sql                  # 3NF schema (9 tables, constraints, 2 reporting views)
│   ├── 02_sample_data.sql             # Seed data (>= 5 rows/master table, 18 daily cost rows)
│   └── 03_reports.sql                 # Report queries (R1–R3) & multi-table transaction demo
├── CloudFinOpsCostOptimiser/
│   ├── CloudFinOpsCostOptimiser.csproj
│   ├── appsettings.json               # SQL Server connection settings (no hardcoded credentials)
│   ├── Entity/                        # Domain models (private backing fields, properties, constructors)
│   │   ├── CloudAccount.cs
│   │   ├── Team.cs
│   │   ├── Resource.cs
│   │   ├── Tag.cs
│   │   ├── ResourceTag.cs
│   │   ├── DailyCostRecord.cs
│   │   ├── Budget.cs
│   │   ├── Alert.cs
│   │   ├── Recommendation.cs
│   │   └── ReportModels.cs
│   ├── Exceptions/                    # User-defined exception hierarchy (: Exception)
│   │   ├── FinOpsException.cs
│   │   ├── DuplicateCostRecordException.cs
│   │   ├── TeamAllocationException.cs
│   │   ├── DuplicateBudgetAlertException.cs
│   │   ├── InvalidRecommendationStateException.cs
│   │   ├── EntityNotFoundException.cs
│   │   └── ValidationException.cs
│   ├── Util/                          # Configuration reader & database connection utility
│   │   ├── PropertyReader.cs
│   │   └── DbConnectionUtil.cs
│   ├── Dao/                           # Modular ADO.NET interfaces & implementations
│   │   ├── IAccountResourceDao.cs / AccountResourceDaoImpl.cs
│   │   ├── ICostDao.cs / CostDaoImpl.cs
│   │   ├── IBudgetDao.cs / BudgetDaoImpl.cs
│   │   ├── IRecommendationDao.cs / RecommendationDaoImpl.cs
│   │   └── IReportDao.cs / ReportDaoImpl.cs
│   ├── Services/                      # Modular service interfaces & business rule implementations
│   │   ├── IAccountResourceService.cs / AccountResourceServiceImpl.cs
│   │   ├── ICostService.cs / CostServiceImpl.cs
│   │   ├── IBudgetService.cs / BudgetServiceImpl.cs
│   │   ├── IRecommendationService.cs / RecommendationServiceImpl.cs
│   │   └── IReportService.cs / ReportServiceImpl.cs
│   └── Main/
│       └── MainModule.cs              # Loop-driven console UI & entry point
└── CloudFinOpsCostOptimiser.Tests/
    ├── CloudFinOpsCostOptimiser.Tests.csproj
    ├── CostAndAllocationTests.cs
    ├── BudgetAndAlertTests.cs
    ├── RecommendationLifecycleTests.cs
    └── ReportAndDemoScenarioTests.cs
```

---

## 3. Setup Instructions

### Prerequisites
- **.NET SDK 8.0 or later** (built and tested with `.NET 11.0.100`)
- **Microsoft SQL Server** (LocalDB, Express, or Developer Edition)
- **SQL Server Management Studio (SSMS)** or `sqlcmd`

### Step 1: Clone the Repository
```powershell
git clone <https://github.com/prishasanthosh/Cloud-FinOps-Cost-Optimiser.git>
cd CloudFinOpsCostOptimiser
```

### Step 2: Create the Database & Load Sample Data
1. Open **SQL Server Management Studio (SSMS)** and connect to your SQL Server instance (`localhost`).
2. Open and execute **`database/01_schema.sql`** to create the `CloudFinOpsDb` database, all 9 normalised (3NF) tables (`CloudAccounts`, `Teams`, `Resources`, `Tags`, `ResourceTags`, `DailyCostRecords`, `Budgets`, `Alerts`, `Recommendations`), constraints, and views (`vw_TeamMonthlyCost`, `vw_ResourceCostSummary`).
3. Open and execute **`database/02_sample_data.sql`** to populate sample accounts, teams, resources, tags, 18 current-month daily cost records, budgets, alerts, and recommendations.
4. *(Optional)* Run **`database/03_reports.sql`** to verify the SQL queries for Reports **R1–R3** and the multi-table recommendation transaction.

### Step 3: Configure Database Connection (`appsettings.json`)
Open `CloudFinOpsCostOptimiser/appsettings.json` and update the settings for your SQL Server instance:

```json
{
  "DatabaseSettings": {
    "Server": "localhost",
    "Port": 1433,
    "Database": "CloudFinOpsDb",
    "UserId": "",
    "Password": "",
    "IntegratedSecurity": true,
    "TrustServerCertificate": true
  }
}
```
- Set `"IntegratedSecurity": true` to use **Windows Authentication**.
- If using **SQL Server Authentication**, set `"IntegratedSecurity": false` and provide `"UserId"` and `"Password"`.

---

## 4. How to Build & Run the Application

From the solution root directory (`CloudFinOpsCostOptimiser/`):

```powershell
dotnet restore
dotnet build
dotnet run --project CloudFinOpsCostOptimiser
```

### Console Menu Options
| Option | Feature / Report | Reference |
| :---: | :--- | :---: |
| `1` | Register Cloud Account | FR1 |
| `2` | Register Team | FR1 |
| `3` | Register Cloud Resource | FR1 |
| `4` | Tag a Resource (`team` or metadata tag) | FR1 |
| `5` | Add Daily Cost & Utilisation Record | FR2, FR3, FR4 |
| `6` | View Monthly Cost Allocation by Team | FR3 |
| `7` | Define / Update Team Monthly Budget | FR4 |
| `8` | View Team Budget Status, Month-End Forecast & Alerts | FR4 |
| `9` | Generate, Review, Accept, Reject, or Apply Recommendations | FR5 |
| `10` | Report R1: Month-to-Date Cost per Team | R1 |
| `11` | Report R2: Top 10 Most Expensive Resources | R2 |
| `12` | Report R3: Savings Identified vs. Savings Realised | R3 |
| `13` | Import Daily Cost Records from CSV | Optional Extra |
| `0` | Exit | — |

---

## 5. How to Run Unit Tests & Generate the Coverage Report

The NUnit test project (`CloudFinOpsCostOptimiser.Tests`) contains **20 automated test cases** covering business rules **BR1–BR4**, core calculations and lifecycles, reports **R1–R3**, exception handling, input validation, CSV import, and demo scenarios **A1–A2**. Each test cleans up its own temporary records in `[TearDown]` so tests run reliably in any order.

### Run All NUnit Tests
```powershell
dotnet test --configuration Release --logger "console;verbosity=normal"
```

### Generate HTML & Text Code Coverage Reports
1. Install `ReportGenerator` (one-time setup):
   ```powershell
   dotnet tool install -g dotnet-reportgenerator-globaltool
   ```
2. Run tests with Cobertura coverage collection and generate the report:
   ```powershell
   Remove-Item -Recurse -Force CloudFinOpsCostOptimiser.Tests\TestResults, TestCoverageReport -ErrorAction SilentlyContinue

   dotnet test --configuration Release --collect:"XPlat Code Coverage"

   reportgenerator `
     -reports:"CloudFinOpsCostOptimiser.Tests\TestResults\**\coverage.cobertura.xml" `
     -targetdir:"TestCoverageReport" `
     -reporttypes:"Html;TextSummary;MarkdownSummaryGithub"
   ```
3. View the coverage summary in the terminal or open the HTML dashboard:
   ```powershell
   Get-Content TestCoverageReport\Summary.txt
   Start-Process TestCoverageReport\index.html
   ```

### Test Coverage Summary
| Test Fixture | Test Cases | Scenarios Covered |
| :--- | :---: | :--- |
| `CostAndAllocationTests` | 6 | TC01 (BR1), TC02 (BR2), TC08 (Validation), CSV Import |
| `BudgetAndAlertTests` | 5 | TC03 (BR3), TC05 (Budget % & Forecast), TC08 (Validation) |
| `RecommendationLifecycleTests` | 5 | TC04 (BR4), TC05 (Lifecycle), FR5 (Low-Utilisation Scan) |
| `ReportAndDemoScenarioTests` | 4 | TC06 (Reports R1–R3), TC07 (Not Found), Demo Scenarios A1 & A2 |
| **Total** | **20** | **All Functional & Business Rule Requirements** |

---

## 6. Business Rules & Core Logic

- **BR1 (No Duplicate Daily Cost Records):** Adding a second cost record for the same `(resource_id, usage_date)` is blocked by service validation and `UQ_DailyCost_Resource_Date`, throwing `DuplicateCostRecordException`.
- **BR2 (Unallocated Cost Group):** Resources without a `team` tag roll up under `Unallocated` in team allocations and Report R1. Assigning a `team` tag for an unregistered team throws `TeamAllocationException`.
- **BR3 (Single Threshold Alert per Month):** Crossing a team's budget threshold raises at most one alert per threshold per month (`UQ_Alerts_Budget_Month_Threshold` + `DuplicateBudgetAlertException`).
- **BR4 (Recommendation Lifecycle):** Recommendations move through `Open` -> `Accepted` -> `Applied` (or `Open` -> `Rejected`). Calling `ApplyRecommendation` on a non-`Accepted` recommendation throws `InvalidRecommendationStateException`. Applying an `Accepted` recommendation updates both `Recommendations` and `Resources` (`status = 'Optimised'`) inside a single SQL transaction.
- **Budget & Forecast Formulas:**
  - $\text{Consumed \%} = \left(\frac{\text{Month-to-Date Spend}}{\text{Monthly Limit}}\right) \times 100$
  - $\text{Month-End Forecast} = \left(\frac{\text{Month-to-Date Spend}}{\text{Elapsed Days}}\right) \times \text{Total Days in Month}$

---

## 7. Assumptions

1. **Single Team Ownership per Resource:** Each resource belongs to at most one team at a time; assigning a new `team` tag replaces any existing `team` tag on that resource while preserving metadata tags (such as `env=Production`).
2. **Relational Link Between `Tags` and `Teams`:** `Tags.team_id` is a nullable foreign key referencing `Teams(team_id)` populated automatically when `tag_key = 'team'`, ensuring full referential integrity across all 9 tables in the ER diagram while supporting generic key-value tags.
3. **Low-Utilisation Threshold:** Automated recommendation generation scans resources whose overall average utilisation across recorded daily cost entries is strictly below `30.00%`.
4. **Savings Calculation (Report R3):** *Savings Identified* sums `estimated_monthly_savings` across all non-rejected recommendations (`Open`, `Accepted`, `Applied`), while *Savings Realised* sums `Applied` recommendations.

---

## 8. Screenshots

> *ER Diagram*
![alt text](CloudFinOps_ER_Diagram.png)

> *Console Menu*

---

## 9. AI Assistant Disclosure

An AI coding assistant was used during initial planning, boilerplate scaffolding, and NUnit test structuring. All database scripts, entity models, ADO.NET queries, business rule validations, and unit tests were reviewed, executed against SQL Server, and verified for presentation.