using CloudFinOpsCostOptimiser.Entity;

namespace CloudFinOpsCostOptimiser.Services
{
    public interface IReportService
    {
        List<TeamMonthlyCostReport> GetMonthToDateCostPerTeam(string billingMonth);
        List<ExpensiveResourceReport> GetTopTenExpensiveResources();
        SavingsSummaryReport GetSavingsIdentifiedVsRealised();
    }
}