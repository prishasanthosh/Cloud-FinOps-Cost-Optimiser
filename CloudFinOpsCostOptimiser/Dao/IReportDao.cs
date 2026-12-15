using CloudFinOpsCostOptimiser.Entity;

namespace CloudFinOpsCostOptimiser.Dao
{
    public interface IReportDao
    {
        List<TeamMonthlyCostReport> GetMonthToDateCostPerTeam(string billingMonth);
        List<ExpensiveResourceReport> GetTopTenExpensiveResources();
        SavingsSummaryReport GetSavingsIdentifiedVsRealised();
    }
}