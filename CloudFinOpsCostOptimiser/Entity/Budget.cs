namespace CloudFinOpsCostOptimiser.Entity
{
    public class Budget
    {
        private int _budgetId;
        private int _teamId;
        private string _budgetMonth = string.Empty;
        private decimal _monthlyLimit;
        private decimal _thresholdPercent;

        public Budget() { }

        public Budget(int budgetId, int teamId, string budgetMonth, decimal monthlyLimit, decimal thresholdPercent)
        {
            _budgetId = budgetId;
            _teamId = teamId;
            _budgetMonth = budgetMonth;
            _monthlyLimit = monthlyLimit;
            _thresholdPercent = thresholdPercent;
        }

        public int BudgetId { get => _budgetId; set => _budgetId = value; }
        public int TeamId { get => _teamId; set => _teamId = value; }
        public string BudgetMonth { get => _budgetMonth; set => _budgetMonth = value; }
        public decimal MonthlyLimit { get => _monthlyLimit; set => _monthlyLimit = value; }
        public decimal ThresholdPercent { get => _thresholdPercent; set => _thresholdPercent = value; }
    }
}