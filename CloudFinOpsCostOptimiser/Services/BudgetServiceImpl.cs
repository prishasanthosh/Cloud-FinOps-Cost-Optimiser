using System.Globalization;
using CloudFinOpsCostOptimiser.Dao;
using CloudFinOpsCostOptimiser.Entity;
using CloudFinOpsCostOptimiser.Exceptions;

namespace CloudFinOpsCostOptimiser.Services
{
    public class BudgetServiceImpl : IBudgetService
    {
        private readonly IBudgetDao _budgetDao;
        private readonly IAccountResourceDao _accountResourceDao;
        private readonly ICostDao _costDao;

        public BudgetServiceImpl()
            : this(new BudgetDaoImpl(), new AccountResourceDaoImpl(), new CostDaoImpl()) { }

        public BudgetServiceImpl(IBudgetDao budgetDao, IAccountResourceDao accountResourceDao, ICostDao costDao)
        {
            _budgetDao = budgetDao;
            _accountResourceDao = accountResourceDao;
            _costDao = costDao;
        }

        public Budget DefineTeamBudget(int teamId, string budgetMonth, decimal monthlyLimit, decimal thresholdPercent = 80.00m)
        {
            ValidateMonthFormat(budgetMonth);

            if (monthlyLimit <= 0)
            {
                throw new ValidationException("Monthly budget limit must be greater than zero.");
            }

            if (thresholdPercent <= 0 || thresholdPercent > 100)
            {
                throw new ValidationException("Threshold percentage must be between 1 and 100.");
            }

            if (_accountResourceDao.GetTeamById(teamId) == null)
            {
                throw new EntityNotFoundException($"Team with ID {teamId} was not found.");
            }

            var budget = new Budget(0, teamId, budgetMonth.Trim(), monthlyLimit, thresholdPercent);
            return _budgetDao.UpsertBudget(budget);
        }

        public BudgetStatusSummary GetBudgetStatus(int teamId, string budgetMonth, int? elapsedDaysOverride = null)
        {
            ValidateMonthFormat(budgetMonth);

            Team team = _accountResourceDao.GetTeamById(teamId)
                ?? throw new EntityNotFoundException($"Team with ID {teamId} was not found.");

            Budget budget = _budgetDao.GetBudgetByTeamAndMonth(teamId, budgetMonth)
                ?? throw new EntityNotFoundException($"No budget defined for team '{team.TeamName}' in {budgetMonth}.");

            decimal mtdSpend = _costDao.GetTeamMonthlySpend(teamId, budgetMonth);
            decimal consumedPercent = Math.Round((mtdSpend / budget.MonthlyLimit) * 100m, 2);

            DateTime parsedMonth = DateTime.ParseExact(budgetMonth + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture);
            int totalDaysInMonth = DateTime.DaysInMonth(parsedMonth.Year, parsedMonth.Month);
            int elapsedDays = elapsedDaysOverride ??
                (parsedMonth.Year == DateTime.Today.Year && parsedMonth.Month == DateTime.Today.Month
                    ? Math.Max(1, DateTime.Today.Day)
                    : totalDaysInMonth);

            decimal dailyAverage = mtdSpend / elapsedDays;
            decimal monthEndForecast = Math.Round(dailyAverage * totalDaysInMonth, 2);
            bool alertRaised = _budgetDao.AlertExists(budget.BudgetId, budgetMonth, budget.ThresholdPercent);

            return new BudgetStatusSummary(
                budget.BudgetId,
                teamId,
                team.TeamName,
                budgetMonth,
                budget.MonthlyLimit,
                budget.ThresholdPercent,
                mtdSpend,
                consumedPercent,
                monthEndForecast,
                alertRaised
            );
        }

        public Alert? EvaluateAndRaiseAlertIfNeeded(int teamId, string budgetMonth)
        {
            Budget? budget = _budgetDao.GetBudgetByTeamAndMonth(teamId, budgetMonth);
            if (budget == null) return null;

            decimal mtdSpend = _costDao.GetTeamMonthlySpend(teamId, budgetMonth);
            decimal consumedPercent = Math.Round((mtdSpend / budget.MonthlyLimit) * 100m, 2);

            if (consumedPercent < budget.ThresholdPercent)
            {
                return null;
            }

            // BR3: Raise alert only once per threshold per month
            if (_budgetDao.AlertExists(budget.BudgetId, budgetMonth, budget.ThresholdPercent))
            {
                return null;
            }

            Team? team = _accountResourceDao.GetTeamById(teamId);
            string teamLabel = team?.TeamName ?? $"Team #{teamId}";
            string message = $"{teamLabel} crossed {budget.ThresholdPercent:F2}% of {budgetMonth} budget (${mtdSpend:F2} / ${budget.MonthlyLimit:F2}).";

            var alert = new Alert(0, budget.BudgetId, budgetMonth, budget.ThresholdPercent, mtdSpend, consumedPercent, message, DateTime.Now);
            return _budgetDao.AddAlert(alert);
        }

        public Alert RaiseManualThresholdAlert(int teamId, string budgetMonth)
        {
            ValidateMonthFormat(budgetMonth);

            Team team = _accountResourceDao.GetTeamById(teamId)
                ?? throw new EntityNotFoundException($"Team with ID {teamId} was not found.");

            Budget budget = _budgetDao.GetBudgetByTeamAndMonth(teamId, budgetMonth)
                ?? throw new EntityNotFoundException($"No budget defined for team '{team.TeamName}' in {budgetMonth}.");

            if (_budgetDao.AlertExists(budget.BudgetId, budgetMonth, budget.ThresholdPercent))
            {
                throw new DuplicateBudgetAlertException(
                    $"BR3 Violation: Budget alert for '{team.TeamName}' at {budget.ThresholdPercent:F2}% has already been raised for {budgetMonth}.");
            }

            decimal mtdSpend = _costDao.GetTeamMonthlySpend(teamId, budgetMonth);
            decimal consumedPercent = Math.Round((mtdSpend / budget.MonthlyLimit) * 100m, 2);
            string message = $"{team.TeamName} threshold alert ({budget.ThresholdPercent:F2}%) for {budgetMonth}: ${mtdSpend:F2} / ${budget.MonthlyLimit:F2}.";

            var alert = new Alert(0, budget.BudgetId, budgetMonth, budget.ThresholdPercent, mtdSpend, consumedPercent, message, DateTime.Now);
            return _budgetDao.AddAlert(alert);
        }

        public List<Alert> GetAlertsForMonth(string alertMonth)
        {
            ValidateMonthFormat(alertMonth);
            return _budgetDao.GetAlertsByMonth(alertMonth);
        }

        private static void ValidateMonthFormat(string budgetMonth)
        {
            if (string.IsNullOrWhiteSpace(budgetMonth) ||
                !DateTime.TryParseExact(budgetMonth.Trim() + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            {
                throw new ValidationException("Month must be in valid 'YYYY-MM' format (e.g., 2026-12).");
            }
        }
    }
}