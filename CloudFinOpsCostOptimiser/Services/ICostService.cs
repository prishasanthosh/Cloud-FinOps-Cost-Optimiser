using CloudFinOpsCostOptimiser.Entity;

namespace CloudFinOpsCostOptimiser.Services
{
    public interface ICostService
    {
        (DailyCostRecord Record, Alert? TriggeredAlert) AddDailyCostRecord(int resourceId, DateTime usageDate, decimal costAmount, decimal avgUtilisation);
        List<DailyCostRecord> GetCostRecordsForResource(int resourceId);
        List<TeamMonthlyCostReport> GetTeamCostAllocations(string billingMonth);
        int ImportCostRecordsFromCsv(string csvFilePath);
    }
}