using CloudFinOpsCostOptimiser.Entity;

namespace CloudFinOpsCostOptimiser.Services
{
    public interface IBudgetService
    {
        Budget DefineTeamBudget(int teamId, string budgetMonth, decimal monthlyLimit, decimal thresholdPercent = 80.00m);
        BudgetStatusSummary GetBudgetStatus(int teamId, string budgetMonth, int? elapsedDaysOverride = null);
        Alert? EvaluateAndRaiseAlertIfNeeded(int teamId, string budgetMonth);
        Alert RaiseManualThresholdAlert(int teamId, string budgetMonth);
        List<Alert> GetAlertsForMonth(string alertMonth);
    }
}