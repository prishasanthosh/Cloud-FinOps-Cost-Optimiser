using System.Globalization;
using CloudFinOpsCostOptimiser.Entity;
using CloudFinOpsCostOptimiser.Exceptions;
using CloudFinOpsCostOptimiser.Services;
using CloudFinOpsCostOptimiser.Util;
using Microsoft.Data.SqlClient;

namespace CloudFinOpsCostOptimiser.Main
{
    public class MainModule
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=================================================================");
            Console.WriteLine("             CLOUD FINOPS COST OPTIMISER (C# / .NET)             ");
            Console.WriteLine("=================================================================");

            IAccountResourceService accountResourceService;
            ICostService costService;
            IBudgetService budgetService;
            IRecommendationService recommendationService;
            IReportService reportService;

            try
            {
                accountResourceService = new AccountResourceServiceImpl();
                budgetService = new BudgetServiceImpl();
                costService = new CostServiceImpl();
                recommendationService = new RecommendationServiceImpl();
                reportService = new ReportServiceImpl();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[Startup Error] Unable to connect to SQL Server: {ex.Message}");
                Console.WriteLine("Verify SQL Server is running, CloudFinOpsDb is created, and appsettings.json is configured.");
                Console.ResetColor();
                return;
            }

            bool running = true;
            while (running)
            {
                PrintMenu();
                Console.Write("Select an option (0-13): ");
                string? choice = Console.ReadLine()?.Trim();

                Console.WriteLine();
                try
                {
                    switch (choice)
                    {
                        case "1":
                            HandleRegisterCloudAccount(accountResourceService);
                            break;
                        case "2":
                            HandleRegisterTeam(accountResourceService);
                            break;
                        case "3":
                            HandleRegisterResource(accountResourceService);
                            break;
                        case "4":
                            HandleTagResource(accountResourceService);
                            break;
                        case "5":
                            HandleAddDailyCostRecord(costService);
                            break;
                        case "6":
                            HandleViewTeamCostAllocation(costService);
                            break;
                        case "7":
                            HandleDefineTeamBudget(budgetService);
                            break;
                        case "8":
                            HandleViewBudgetStatusAndAlerts(budgetService);
                            break;
                        case "9":
                            HandleManageRecommendations(recommendationService);
                            break;
                        case "10":
                            HandleReportR1(reportService);
                            break;
                        case "11":
                            HandleReportR2(reportService);
                            break;
                        case "12":
                            HandleReportR3(reportService);
                            break;
                        case "13":
                            HandleCsvImport(costService);
                            break;
                        case "0":
                            running = false;
                            Console.WriteLine("Exiting Cloud FinOps Cost Optimiser. Goodbye!");
                            break;
                        default:
                            PrintWarning("Invalid menu option. Please enter a number between 0 and 13.");
                            break;
                    }
                }
                catch (DuplicateCostRecordException ex)
                {
                    PrintError($"[Duplicate Cost Record] {ex.Message}");
                }
                catch (TeamAllocationException ex)
                {
                    PrintError($"[Team Allocation Error] {ex.Message}");
                }
                catch (DuplicateBudgetAlertException ex)
                {
                    PrintError($"[Duplicate Budget Alert] {ex.Message}");
                }
                catch (InvalidRecommendationStateException ex)
                {
                    PrintError($"[Invalid Recommendation State] {ex.Message}");
                }
                catch (EntityNotFoundException ex)
                {
                    PrintError($"[Record Not Found] {ex.Message}");
                }
                catch (ValidationException ex)
                {
                    PrintError($"[Validation Error] {ex.Message}");
                }
                catch (FinOpsException ex)
                {
                    PrintError($"[FinOps Error] {ex.Message}");
                }
                catch (SqlException ex)
                {
                    PrintError($"[Database Error] {ex.Message}");
                }
                catch (Exception ex)
                {
                    PrintError($"[Unexpected Error] {ex.Message}");
                }
            }

            DbConnectionUtil.CloseConnection();
        }

        private static void PrintMenu()
        {
            Console.WriteLine("\n------------------------- MAIN MENU -------------------------");
            Console.WriteLine(" [FR1] Registration & Tagging");
            Console.WriteLine("   1. Register Cloud Account");
            Console.WriteLine("   2. Register Team");
            Console.WriteLine("   3. Register Cloud Resource");
            Console.WriteLine("   4. Tag a Resource (Assign Team or Metadata Tag)");
            Console.WriteLine(" [FR2 & FR3] Daily Costs & Team Allocation");
            Console.WriteLine("   5. Add Daily Cost & Utilisation Record");
            Console.WriteLine("   6. View Monthly Cost Allocation by Team");
            Console.WriteLine(" [FR4] Budgets, Forecasting & Alerts");
            Console.WriteLine("   7. Define / Update Team Monthly Budget");
            Console.WriteLine("   8. View Team Budget Status, Month-End Forecast & Alerts");
            Console.WriteLine(" [FR5] Optimisation Recommendations");
            Console.WriteLine("   9. Generate, Review, Accept, Reject, or Apply Recommendations");
            Console.WriteLine(" [R1-R3] FinOps Reports & Extras");
            Console.WriteLine("  10. Report R1: Month-to-Date Cost per Team");
            Console.WriteLine("  11. Report R2: Top 10 Most Expensive Resources");
            Console.WriteLine("  12. Report R3: Savings Identified vs. Savings Realised");
            Console.WriteLine("  13. Import Daily Cost Records from CSV (Optional Extra)");
            Console.WriteLine("   0. Exit");
            Console.WriteLine("-------------------------------------------------------------");
        }

        // -------------------- FR1 Handlers --------------------

        private static void HandleRegisterCloudAccount(IAccountResourceService service)
        {
            Console.WriteLine("--- Register Cloud Account ---");
            string code = ReadRequiredString("Account Code (e.g., AWS-PROD-010): ");
            string name = ReadRequiredString("Account Name: ");
            string provider = ReadRequiredString("Cloud Provider (AWS / Azure / GCP): ");

            CloudAccount created = service.RegisterCloudAccount(code, name, provider);
            PrintSuccess($"Cloud Account registered! ID: {created.AccountId} | Code: {created.AccountCode} | Name: {created.AccountName}");
        }

        private static void HandleRegisterTeam(IAccountResourceService service)
        {
            Console.WriteLine("--- Register Team ---");
            string teamName = ReadRequiredString("Team Name: ");
            string ownerName = ReadRequiredString("Team Owner Name: ");
            string ownerEmail = ReadRequiredString("Team Owner Email: ");

            Team created = service.RegisterTeam(teamName, ownerName, ownerEmail);
            PrintSuccess($"Team registered! ID: {created.TeamId} | Team: {created.TeamName} | Owner: {created.OwnerName}");
        }

        private static void HandleRegisterResource(IAccountResourceService service)
        {
            Console.WriteLine("--- Register Cloud Resource ---");
            List<CloudAccount> accounts = service.GetAllCloudAccounts();
            if (accounts.Count == 0)
            {
                PrintWarning("No cloud accounts found. Register a cloud account first.");
                return;
            }

            Console.WriteLine("Available Cloud Accounts:");
            foreach (var acc in accounts)
            {
                Console.WriteLine($"  [{acc.AccountId}] {acc.AccountCode} - {acc.AccountName} ({acc.Provider})");
            }

            int accountId = ReadPositiveInt("Enter Cloud Account ID: ");
            string code = ReadRequiredString("Resource Code (e.g., i-0987654321): ");
            string name = ReadRequiredString("Resource Name: ");
            string type = ReadRequiredString("Resource Type (e.g., Compute VM, Managed Database): ");
            string region = ReadRequiredString("Region (e.g., ap-south-1): ");

            Resource created = service.RegisterResource(accountId, code, name, type, region);
            PrintSuccess($"Resource registered! ID: {created.ResourceId} | Code: {created.ResourceCode} | Name: {created.ResourceName}");
        }

        private static void HandleTagResource(IAccountResourceService service)
        {
            Console.WriteLine("--- Tag a Resource ---");
            PrintResourcesSummary(service);

            int resourceId = ReadPositiveInt("Enter Resource ID to tag: ");
            string key = ReadRequiredString("Tag Key (use 'team' to allocate to a team, or e.g. 'env'): ");
            string value = ReadRequiredString("Tag Value: ");

            Tag tag = service.TagResource(resourceId, key, value);
            string allocatedTeam = service.GetAllocatedTeamForResource(resourceId);
            PrintSuccess($"Tag '{tag.TagKey}={tag.TagValue}' assigned to Resource #{resourceId}. Current Team Allocation: {allocatedTeam}");
        }

        // -------------------- FR2 & FR3 Handlers --------------------

        private static void HandleAddDailyCostRecord(ICostService costService)
        {
            Console.WriteLine("--- Add Daily Cost & Utilisation Record ---");
            int resourceId = ReadPositiveInt("Enter Resource ID: ");
            DateTime usageDate = ReadDate("Usage Date (YYYY-MM-DD): ");
            decimal costAmount = ReadNonNegativeDecimal("Cost Amount ($): ");
            decimal avgUtil = ReadPercentage("Average Utilisation (0-100%): ");

            var (record, alert) = costService.AddDailyCostRecord(resourceId, usageDate, costAmount, avgUtil);
            PrintSuccess($"Cost record #{record.CostId} saved for Resource #{record.ResourceId} on {record.UsageDate:yyyy-MM-dd}: ${record.CostAmount:F2} ({record.AvgUtilisation:F2}% util).");

            if (alert != null)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n[BUDGET ALERT TRIGGERED] {alert.Message}");
                Console.ResetColor();
            }
        }

        private static void HandleViewTeamCostAllocation(ICostService costService)
        {
            Console.WriteLine("--- Monthly Cost Allocation by Team ---");
            string month = ReadYearMonth($"Billing Month (YYYY-MM) [default {DateTime.Today:yyyy-MM}]: ", allowEmptyDefault: true);

            List<TeamMonthlyCostReport> rows = costService.GetTeamCostAllocations(month);
            if (rows.Count == 0)
            {
                PrintWarning($"No cost records found for {month}.");
                return;
            }

            Console.WriteLine($"\n{"Team Name",-26} | {"Month",-8} | {"Resources",9} | {"Total Cost",14}");
            Console.WriteLine(new string('-', 66));
            foreach (var r in rows)
            {
                Console.WriteLine($"{r.TeamName,-26} | {r.BillingMonth,-8} | {r.ActiveResources,9} | ${r.MonthToDateCost,13:F2}");
            }
        }

        // -------------------- FR4 Handlers --------------------

        private static void HandleDefineTeamBudget(IBudgetService budgetService)
        {
            Console.WriteLine("--- Define / Update Team Monthly Budget ---");
            int teamId = ReadPositiveInt("Team ID: ");
            string month = ReadYearMonth($"Budget Month (YYYY-MM) [default {DateTime.Today:yyyy-MM}]: ", allowEmptyDefault: true);
            decimal limit = ReadPositiveDecimal("Monthly Budget Limit ($): ");
            decimal threshold = ReadPercentage("Alert Threshold % (1-100, default 80): ", defaultValue: 80.00m);

            Budget saved = budgetService.DefineTeamBudget(teamId, month, limit, threshold);
            PrintSuccess($"Budget #{saved.BudgetId} saved for Team #{saved.TeamId} ({saved.BudgetMonth}): Limit ${saved.MonthlyLimit:F2}, Alert Threshold {saved.ThresholdPercent:F2}%.");
        }

        private static void HandleViewBudgetStatusAndAlerts(IBudgetService budgetService)
        {
            Console.WriteLine("--- Budget Status, Month-End Forecast & Alerts ---");
            int teamId = ReadPositiveInt("Team ID: ");
            string month = ReadYearMonth($"Month (YYYY-MM) [default {DateTime.Today:yyyy-MM}]: ", allowEmptyDefault: true);

            BudgetStatusSummary status = budgetService.GetBudgetStatus(teamId, month);
            Console.WriteLine($"\nTeam               : {status.TeamName} (ID: {status.TeamId})");
            Console.WriteLine($"Month              : {status.BudgetMonth}");
            Console.WriteLine($"Monthly Limit      : ${status.MonthlyLimit:F2} (Threshold: {status.ThresholdPercent:F2}%)");
            Console.WriteLine($"Month-to-Date Spend: ${status.MonthToDateSpend:F2} ({status.ConsumedPercent:F2}% consumed)");
            Console.WriteLine($"Month-End Forecast : ${status.MonthEndForecast:F2}");
            Console.WriteLine($"Threshold Alerted  : {(status.AlertRaised ? "YES" : "NO")}");

            List<Alert> alerts = budgetService.GetAlertsForMonth(month);
            if (alerts.Count > 0)
            {
                Console.WriteLine($"\nAlerts Raised in {month}:");
                foreach (var a in alerts)
                {
                    Console.WriteLine($"  - [Alert #{a.AlertId}] {a.Message} (Raised: {a.RaisedAt:yyyy-MM-dd HH:mm})");
                }
            }
        }

        // -------------------- FR5 Handlers --------------------

        private static void HandleManageRecommendations(IRecommendationService recService)
        {
            Console.WriteLine("--- Optimisation Recommendations ---");
            Console.WriteLine("  1. Auto-Generate Recommendations for Low-Utilisation Resources (< 30%)");
            Console.WriteLine("  2. Create Manual Recommendation");
            Console.WriteLine("  3. View All Recommendations");
            Console.WriteLine("  4. Accept Recommendation (Open -> Accepted)");
            Console.WriteLine("  5. Reject Recommendation (Open -> Rejected)");
            Console.WriteLine("  6. Apply Recommendation  (Accepted -> Applied)");
            Console.Write("Select action (1-6): ");
            string? sub = Console.ReadLine()?.Trim();

            switch (sub)
            {
                case "1":
                    var generated = recService.GenerateLowUtilisationRecommendations(30.00m);
                    PrintSuccess($"Generated {generated.Count} new low-utilisation recommendation(s).");
                    foreach (var g in generated)
                    {
                        Console.WriteLine($"  [#{g.RecommendationId}] Resource #{g.ResourceId}: {g.Description} (Est. Savings: ${g.EstimatedMonthlySavings:F2}/mo)");
                    }
                    break;
                case "2":
                    int resId = ReadPositiveInt("Resource ID: ");
                    string type = ReadRequiredString("Recommendation Type (e.g., Rightsize VM): ");
                    string desc = ReadRequiredString("Description: ");
                    decimal savings = ReadNonNegativeDecimal("Estimated Monthly Savings ($): ");
                    var created = recService.CreateRecommendation(resId, type, desc, savings);
                    PrintSuccess($"Recommendation #{created.RecommendationId} created in '{created.Status}' status.");
                    break;
                case "3":
                    var all = recService.GetAllRecommendations();
                    if (all.Count == 0)
                    {
                        PrintWarning("No recommendations found.");
                        return;
                    }
                    Console.WriteLine($"\n{"ID",4} | {"ResID",5} | {"Status",-10} | {"Est.Savings",12} | {"Type",-24} | Description");
                    Console.WriteLine(new string('-', 95));
                    foreach (var r in all)
                    {
                        Console.WriteLine($"{r.RecommendationId,4} | {r.ResourceId,5} | {r.Status,-10} | ${r.EstimatedMonthlySavings,11:F2} | {r.RecommendationType,-24} | {r.Description}");
                    }
                    break;
                case "4":
                    int acceptId = ReadPositiveInt("Enter Recommendation ID to Accept: ");
                    var accepted = recService.AcceptRecommendation(acceptId);
                    PrintSuccess($"Recommendation #{accepted.RecommendationId} is now '{accepted.Status}'.");
                    break;
                case "5":
                    int rejectId = ReadPositiveInt("Enter Recommendation ID to Reject: ");
                    var rejected = recService.RejectRecommendation(rejectId);
                    PrintSuccess($"Recommendation #{rejected.RecommendationId} is now '{rejected.Status}'.");
                    break;
                case "6":
                    int applyId = ReadPositiveInt("Enter Recommendation ID to Apply: ");
                    var applied = recService.ApplyRecommendation(applyId);
                    PrintSuccess($"Recommendation #{applied.RecommendationId} is now '{applied.Status}' and Resource #{applied.ResourceId} status set to 'Optimised'.");
                    break;
                default:
                    PrintWarning("Invalid recommendation action.");
                    break;
            }
        }

        // -------------------- Reports R1 - R3 & CSV Import --------------------

        private static void HandleReportR1(IReportService reportService)
        {
            string month = ReadYearMonth($"Billing Month (YYYY-MM) [default {DateTime.Today:yyyy-MM}]: ", allowEmptyDefault: true);
            List<TeamMonthlyCostReport> report = reportService.GetMonthToDateCostPerTeam(month);

            Console.WriteLine($"\n=== REPORT R1: Month-to-Date Cost per Team ({month}) ===");
            if (report.Count == 0)
            {
                PrintWarning("No cost records found for this month.");
                return;
            }

            Console.WriteLine($"{"Team Name",-26} | {"Active Resources",16} | {"MTD Cost ($)",14}");
            Console.WriteLine(new string('-', 62));
            decimal grandTotal = 0m;
            foreach (var row in report)
            {
                grandTotal += row.MonthToDateCost;
                Console.WriteLine($"{row.TeamName,-26} | {row.ActiveResources,16} | ${row.MonthToDateCost,13:F2}");
            }
            Console.WriteLine(new string('-', 62));
            Console.WriteLine($"{"TOTAL",-26} | {"",16} | ${grandTotal,13:F2}");
        }

        private static void HandleReportR2(IReportService reportService)
        {
            List<ExpensiveResourceReport> report = reportService.GetTopTenExpensiveResources();
            Console.WriteLine("\n=== REPORT R2: Top 10 Most Expensive Resources ===");
            if (report.Count == 0)
            {
                PrintWarning("No resource cost records found.");
                return;
            }

            Console.WriteLine($"{"ID",3} | {"Code",-16} | {"Name",-22} | {"Allocated Team",-20} | {"Total Cost",11} | {"Avg Util",8}");
            Console.WriteLine(new string('-', 92));
            foreach (var r in report)
            {
                Console.WriteLine($"{r.ResourceId,3} | {r.ResourceCode,-16} | {r.ResourceName,-22} | {r.AllocatedTeam,-20} | ${r.TotalCost,10:F2} | {r.AvgUtilisationPercent,7:F2}%");
            }
        }

        private static void HandleReportR3(IReportService reportService)
        {
            SavingsSummaryReport summary = reportService.GetSavingsIdentifiedVsRealised();
            Console.WriteLine("\n=== REPORT R3: Savings Identified vs. Savings Realised ===");
            Console.WriteLine($"Total Recommendations : {summary.TotalRecommendations}");
            Console.WriteLine($"Savings Identified    : ${summary.SavingsIdentified:F2}/month (Open + Accepted + Applied)");
            Console.WriteLine($"Savings Realised      : ${summary.SavingsRealised:F2}/month (Applied)");
            Console.WriteLine($"Pending Realisation   : ${summary.PendingSavings:F2}/month (Open + Accepted)");
        }

        private static void HandleCsvImport(ICostService costService)
        {
            Console.WriteLine("--- Import Daily Cost Records from CSV ---");
            Console.WriteLine("Expected CSV columns: resource_id,usage_date,cost_amount,avg_utilisation");
            string path = ReadRequiredString("Enter CSV file path: ");
            int count = costService.ImportCostRecordsFromCsv(path);
            PrintSuccess($"Successfully imported {count} daily cost record(s) from '{path}'.");
        }

        // -------------------- Input Helpers & Console Styling --------------------

        private static void PrintResourcesSummary(IAccountResourceService service)
        {
            var resources = service.GetAllResources();
            Console.WriteLine("Registered Resources:");
            foreach (var r in resources)
            {
                Console.WriteLine($"  [{r.ResourceId}] {r.ResourceCode} - {r.ResourceName} ({r.ResourceType}, {r.Status})");
            }
        }

        private static string ReadRequiredString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }
                PrintWarning("Input cannot be empty. Please try again.");
            }
        }

        private static int ReadPositiveInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine()?.Trim(), out int val) && val > 0)
                {
                    return val;
                }
                PrintWarning("Please enter a valid positive whole number.");
            }
        }

        private static decimal ReadNonNegativeDecimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (decimal.TryParse(Console.ReadLine()?.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal val) && val >= 0)
                {
                    return Math.Round(val, 2);
                }
                PrintWarning("Please enter a valid non-negative decimal amount.");
            }
        }

        private static decimal ReadPositiveDecimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (decimal.TryParse(Console.ReadLine()?.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal val) && val > 0)
                {
                    return Math.Round(val, 2);
                }
                PrintWarning("Please enter a valid amount greater than zero.");
            }
        }

        private static decimal ReadPercentage(string prompt, decimal? defaultValue = null)
        {
            while (true)
            {
                Console.Write(prompt);
                string? raw = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(raw) && defaultValue.HasValue)
                {
                    return defaultValue.Value;
                }

                if (decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal val) && val >= 0 && val <= 100)
                {
                    return Math.Round(val, 2);
                }
                PrintWarning("Please enter a percentage between 0 and 100.");
            }
        }

        private static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (DateTime.TryParseExact(Console.ReadLine()?.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
                {
                    return dt.Date;
                }
                PrintWarning("Invalid date format. Please use YYYY-MM-DD (e.g., 2026-12-15).");
            }
        }

        private static string ReadYearMonth(string prompt, bool allowEmptyDefault = false)
        {
            while (true)
            {
                Console.Write(prompt);
                string? raw = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(raw) && allowEmptyDefault)
                {
                    return DateTime.Today.ToString("yyyy-MM", CultureInfo.InvariantCulture);
                }

                if (!string.IsNullOrEmpty(raw) &&
                    DateTime.TryParseExact(raw + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                {
                    return raw;
                }
                PrintWarning("Invalid month format. Please use YYYY-MM (e.g., 2026-12).");
            }
        }

        private static void PrintSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        private static void PrintWarning(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        private static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }
    }
}