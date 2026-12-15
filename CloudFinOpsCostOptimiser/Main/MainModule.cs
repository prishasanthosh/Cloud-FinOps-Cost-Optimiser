using CloudFinOpsCostOptimiser.Services;
using CloudFinOpsCostOptimiser.Util;

namespace CloudFinOpsCostOptimiser.Main
{
    public class MainModule
    {
        public static void Main(string[] args)
        {
            using var conn = DbConnectionUtil.GetConnection();
            Console.WriteLine($"Connected to SQL Server: {conn.Database} (State: {conn.State})");

            IAccountResourceService accountService = new AccountResourceServiceImpl();
            IReportService reportService = new ReportServiceImpl();

            Console.WriteLine($"Accounts loaded: {accountService.GetAllCloudAccounts().Count}");
            Console.WriteLine($"Teams loaded: {accountService.GetAllTeams().Count}");
            Console.WriteLine($"Top resources loaded: {reportService.GetTopTenExpensiveResources().Count}");
        }
    }
}