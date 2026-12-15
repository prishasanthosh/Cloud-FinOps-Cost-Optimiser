using System.Globalization;
using CloudFinOpsCostOptimiser.Dao;
using CloudFinOpsCostOptimiser.Entity;
using CloudFinOpsCostOptimiser.Exceptions;

namespace CloudFinOpsCostOptimiser.Services
{
    public class ReportServiceImpl : IReportService
    {
        private readonly IReportDao _reportDao;

        public ReportServiceImpl() : this(new ReportDaoImpl()) { }

        public ReportServiceImpl(IReportDao reportDao)
        {
            _reportDao = reportDao;
        }

        public List<TeamMonthlyCostReport> GetMonthToDateCostPerTeam(string billingMonth)
        {
            if (string.IsNullOrWhiteSpace(billingMonth) ||
                !DateTime.TryParseExact(billingMonth.Trim() + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            {
                throw new ValidationException("Billing month must be in 'YYYY-MM' format.");
            }

            return _reportDao.GetMonthToDateCostPerTeam(billingMonth.Trim());
        }

        public List<ExpensiveResourceReport> GetTopTenExpensiveResources()
        {
            return _reportDao.GetTopTenExpensiveResources();
        }

        public SavingsSummaryReport GetSavingsIdentifiedVsRealised()
        {
            return _reportDao.GetSavingsIdentifiedVsRealised();
        }
    }
}