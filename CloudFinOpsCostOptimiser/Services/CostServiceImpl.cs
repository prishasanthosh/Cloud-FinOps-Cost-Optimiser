using System.Globalization;
using CloudFinOpsCostOptimiser.Dao;
using CloudFinOpsCostOptimiser.Entity;
using CloudFinOpsCostOptimiser.Exceptions;

namespace CloudFinOpsCostOptimiser.Services
{
    public class CostServiceImpl : ICostService
    {
        private readonly ICostDao _costDao;
        private readonly IAccountResourceDao _accountResourceDao;
        private readonly IBudgetService _budgetService;

        public CostServiceImpl()
            : this(new CostDaoImpl(), new AccountResourceDaoImpl(), new BudgetServiceImpl()) { }

        public CostServiceImpl(ICostDao costDao, IAccountResourceDao accountResourceDao, IBudgetService budgetService)
        {
            _costDao = costDao;
            _accountResourceDao = accountResourceDao;
            _budgetService = budgetService;
        }

        public (DailyCostRecord Record, Alert? TriggeredAlert) AddDailyCostRecord(int resourceId, DateTime usageDate, decimal costAmount, decimal avgUtilisation)
        {
            if (resourceId <= 0)
            {
                throw new ValidationException("Resource ID must be positive.");
            }

            if (costAmount < 0)
            {
                throw new ValidationException("Cost amount cannot be negative.");
            }

            if (avgUtilisation < 0 || avgUtilisation > 100)
            {
                throw new ValidationException("Average utilisation must be between 0 and 100.");
            }

            if (_accountResourceDao.GetResourceById(resourceId) == null)
            {
                throw new EntityNotFoundException($"Resource with ID {resourceId} was not found.");
            }

            // BR1: Reject duplicate cost record for the same resource and day
            if (_costDao.CostRecordExists(resourceId, usageDate))
            {
                throw new DuplicateCostRecordException(
                    $"BR1 Violation: A cost record already exists for resource ID {resourceId} on {usageDate:yyyy-MM-dd}.");
            }

            var record = new DailyCostRecord(0, resourceId, usageDate.Date, costAmount, avgUtilisation);
            DailyCostRecord saved = _costDao.AddDailyCostRecord(record);

            // Evaluate team budget threshold if resource has a valid team tag
            Alert? alert = null;
            List<Tag> tags = _accountResourceDao.GetTagsForResource(resourceId);
            Tag? teamTag = tags.FirstOrDefault(t => t.TagKey.Equals("team", StringComparison.OrdinalIgnoreCase) && t.TeamId.HasValue);

            if (teamTag?.TeamId != null)
            {
                string monthStr = usageDate.ToString("yyyy-MM", CultureInfo.InvariantCulture);
                alert = _budgetService.EvaluateAndRaiseAlertIfNeeded(teamTag.TeamId.Value, monthStr);
            }

            return (saved, alert);
        }

        public List<DailyCostRecord> GetCostRecordsForResource(int resourceId)
        {
            if (_accountResourceDao.GetResourceById(resourceId) == null)
            {
                throw new EntityNotFoundException($"Resource with ID {resourceId} was not found.");
            }
            return _costDao.GetCostRecordsByResource(resourceId);
        }

        public List<TeamMonthlyCostReport> GetTeamCostAllocations(string billingMonth)
        {
            if (string.IsNullOrWhiteSpace(billingMonth) ||
                !DateTime.TryParseExact(billingMonth.Trim() + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            {
                throw new ValidationException("Billing month must be in 'YYYY-MM' format.");
            }

            // BR2: View groups untagged resources automatically under 'Unallocated'
            return _costDao.GetTeamCostAllocation(billingMonth.Trim());
        }

        public int ImportCostRecordsFromCsv(string csvFilePath)
        {
            if (string.IsNullOrWhiteSpace(csvFilePath) || !File.Exists(csvFilePath))
            {
                throw new ValidationException($"CSV file '{csvFilePath}' was not found.");
            }

            string[] lines = File.ReadAllLines(csvFilePath);
            int importedCount = 0;

            foreach (string rawLine in lines.Skip(1))
            {
                if (string.IsNullOrWhiteSpace(rawLine)) continue;

                string[] parts = rawLine.Split(',');
                if (parts.Length < 4 ||
                    !int.TryParse(parts[0].Trim(), out int resourceId) ||
                    !DateTime.TryParse(parts[1].Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime usageDate) ||
                    !decimal.TryParse(parts[2].Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal costAmount) ||
                    !decimal.TryParse(parts[3].Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal avgUtil))
                {
                    throw new ValidationException($"Invalid CSV row format: '{rawLine}'.");
                }

                AddDailyCostRecord(resourceId, usageDate, costAmount, avgUtil);
                importedCount++;
            }

            return importedCount;
        }
    }
}