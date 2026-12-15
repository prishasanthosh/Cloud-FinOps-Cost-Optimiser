namespace CloudFinOpsCostOptimiser.Entity
{
    public class Alert
    {
        private int _alertId;
        private int _budgetId;
        private string _alertMonth = string.Empty;
        private decimal _thresholdPercent;
        private decimal _actualSpend;
        private decimal _consumedPercent;
        private string _message = string.Empty;
        private DateTime _raisedAt;

        public Alert() { }

        public Alert(int alertId, int budgetId, string alertMonth, decimal thresholdPercent, decimal actualSpend, decimal consumedPercent, string message, DateTime raisedAt)
        {
            _alertId = alertId;
            _budgetId = budgetId;
            _alertMonth = alertMonth;
            _thresholdPercent = thresholdPercent;
            _actualSpend = actualSpend;
            _consumedPercent = consumedPercent;
            _message = message;
            _raisedAt = raisedAt;
        }

        public int AlertId { get => _alertId; set => _alertId = value; }
        public int BudgetId { get => _budgetId; set => _budgetId = value; }
        public string AlertMonth { get => _alertMonth; set => _alertMonth = value; }
        public decimal ThresholdPercent { get => _thresholdPercent; set => _thresholdPercent = value; }
        public decimal ActualSpend { get => _actualSpend; set => _actualSpend = value; }
        public decimal ConsumedPercent { get => _consumedPercent; set => _consumedPercent = value; }
        public string Message { get => _message; set => _message = value; }
        public DateTime RaisedAt { get => _raisedAt; set => _raisedAt = value; }
    }
}