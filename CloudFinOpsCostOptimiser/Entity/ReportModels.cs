namespace CloudFinOpsCostOptimiser.Entity
{
    public class TeamMonthlyCostReport
    {
        private string _teamName = string.Empty;
        private string _billingMonth = string.Empty;
        private int _activeResources;
        private decimal _monthToDateCost;

        public TeamMonthlyCostReport() { }

        public TeamMonthlyCostReport(string teamName, string billingMonth, int activeResources, decimal monthToDateCost)
        {
            _teamName = teamName;
            _billingMonth = billingMonth;
            _activeResources = activeResources;
            _monthToDateCost = monthToDateCost;
        }

        public string TeamName { get => _teamName; set => _teamName = value; }
        public string BillingMonth { get => _billingMonth; set => _billingMonth = value; }
        public int ActiveResources { get => _activeResources; set => _activeResources = value; }
        public decimal MonthToDateCost { get => _monthToDateCost; set => _monthToDateCost = value; }
    }

    public class ExpensiveResourceReport
    {
        private int _resourceId;
        private string _resourceCode = string.Empty;
        private string _resourceName = string.Empty;
        private string _resourceType = string.Empty;
        private string _cloudAccount = string.Empty;
        private string _allocatedTeam = string.Empty;
        private decimal _totalCost;
        private decimal _avgUtilisationPercent;

        public ExpensiveResourceReport() { }

        public ExpensiveResourceReport(int resourceId, string resourceCode, string resourceName, string resourceType, string cloudAccount, string allocatedTeam, decimal totalCost, decimal avgUtilisationPercent)
        {
            _resourceId = resourceId;
            _resourceCode = resourceCode;
            _resourceName = resourceName;
            _resourceType = resourceType;
            _cloudAccount = cloudAccount;
            _allocatedTeam = allocatedTeam;
            _totalCost = totalCost;
            _avgUtilisationPercent = avgUtilisationPercent;
        }

        public int ResourceId { get => _resourceId; set => _resourceId = value; }
        public string ResourceCode { get => _resourceCode; set => _resourceCode = value; }
        public string ResourceName { get => _resourceName; set => _resourceName = value; }
        public string ResourceType { get => _resourceType; set => _resourceType = value; }
        public string CloudAccount { get => _cloudAccount; set => _cloudAccount = value; }
        public string AllocatedTeam { get => _allocatedTeam; set => _allocatedTeam = value; }
        public decimal TotalCost { get => _totalCost; set => _totalCost = value; }
        public decimal AvgUtilisationPercent { get => _avgUtilisationPercent; set => _avgUtilisationPercent = value; }
    }

    public class SavingsSummaryReport
    {
        private int _totalRecommendations;
        private decimal _savingsIdentified;
        private decimal _savingsRealised;
        private decimal _pendingSavings;

        public SavingsSummaryReport() { }

        public SavingsSummaryReport(int totalRecommendations, decimal savingsIdentified, decimal savingsRealised, decimal pendingSavings)
        {
            _totalRecommendations = totalRecommendations;
            _savingsIdentified = savingsIdentified;
            _savingsRealised = savingsRealised;
            _pendingSavings = pendingSavings;
        }

        public int TotalRecommendations { get => _totalRecommendations; set => _totalRecommendations = value; }
        public decimal SavingsIdentified { get => _savingsIdentified; set => _savingsIdentified = value; }
        public decimal SavingsRealised { get => _savingsRealised; set => _savingsRealised = value; }
        public decimal PendingSavings { get => _pendingSavings; set => _pendingSavings = value; }
    }

    public class BudgetStatusSummary
    {
        private int _budgetId;
        private int _teamId;
        private string _teamName = string.Empty;
        private string _budgetMonth = string.Empty;
        private decimal _monthlyLimit;
        private decimal _thresholdPercent;
        private decimal _monthToDateSpend;
        private decimal _consumedPercent;
        private decimal _monthEndForecast;
        private bool _alertRaised;

        public BudgetStatusSummary() { }

        public BudgetStatusSummary(int budgetId, int teamId, string teamName, string budgetMonth, decimal monthlyLimit, decimal thresholdPercent, decimal monthToDateSpend, decimal consumedPercent, decimal monthEndForecast, bool alertRaised)
        {
            _budgetId = budgetId;
            _teamId = teamId;
            _teamName = teamName;
            _budgetMonth = budgetMonth;
            _monthlyLimit = monthlyLimit;
            _thresholdPercent = thresholdPercent;
            _monthToDateSpend = monthToDateSpend;
            _consumedPercent = consumedPercent;
            _monthEndForecast = monthEndForecast;
            _alertRaised = alertRaised;
        }

        public int BudgetId { get => _budgetId; set => _budgetId = value; }
        public int TeamId { get => _teamId; set => _teamId = value; }
        public string TeamName { get => _teamName; set => _teamName = value; }
        public string BudgetMonth { get => _budgetMonth; set => _budgetMonth = value; }
        public decimal MonthlyLimit { get => _monthlyLimit; set => _monthlyLimit = value; }
        public decimal ThresholdPercent { get => _thresholdPercent; set => _thresholdPercent = value; }
        public decimal MonthToDateSpend { get => _monthToDateSpend; set => _monthToDateSpend = value; }
        public decimal ConsumedPercent { get => _consumedPercent; set => _consumedPercent = value; }
        public decimal MonthEndForecast { get => _monthEndForecast; set => _monthEndForecast = value; }
        public bool AlertRaised { get => _alertRaised; set => _alertRaised = value; }
    }
}