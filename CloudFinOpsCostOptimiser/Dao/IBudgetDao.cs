using CloudFinOpsCostOptimiser.Entity;

namespace CloudFinOpsCostOptimiser.Dao
{
    public interface IBudgetDao
    {
        Budget UpsertBudget(Budget budget);
        Budget? GetBudgetByTeamAndMonth(int teamId, string budgetMonth);
        List<Budget> GetAllBudgets();
        bool AlertExists(int budgetId, string alertMonth, decimal thresholdPercent);
        Alert AddAlert(Alert alert);
        List<Alert> GetAlertsByMonth(string alertMonth);
    }
}