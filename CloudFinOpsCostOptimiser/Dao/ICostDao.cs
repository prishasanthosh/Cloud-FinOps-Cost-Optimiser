using CloudFinOpsCostOptimiser.Entity;

namespace CloudFinOpsCostOptimiser.Dao
{
    public interface ICostDao
    {
        bool CostRecordExists(int resourceId, DateTime usageDate);
        DailyCostRecord AddDailyCostRecord(DailyCostRecord record);
        List<DailyCostRecord> GetCostRecordsByResource(int resourceId);
        List<TeamMonthlyCostReport> GetTeamCostAllocation(string billingMonth);
        decimal GetTeamMonthlySpend(int teamId, string billingMonth);
        List<(int ResourceId, decimal AvgUtilisation)> GetLowUtilisationResources(decimal thresholdPercent);
    }
}