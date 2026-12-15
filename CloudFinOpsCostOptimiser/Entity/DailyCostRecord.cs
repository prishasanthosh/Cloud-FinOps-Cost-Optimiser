namespace CloudFinOpsCostOptimiser.Entity
{
    public class DailyCostRecord
    {
        private int _costId;
        private int _resourceId;
        private DateTime _usageDate;
        private decimal _costAmount;
        private decimal _avgUtilisation;

        public DailyCostRecord() { }

        public DailyCostRecord(int costId, int resourceId, DateTime usageDate, decimal costAmount, decimal avgUtilisation)
        {
            _costId = costId;
            _resourceId = resourceId;
            _usageDate = usageDate;
            _costAmount = costAmount;
            _avgUtilisation = avgUtilisation;
        }

        public int CostId { get => _costId; set => _costId = value; }
        public int ResourceId { get => _resourceId; set => _resourceId = value; }
        public DateTime UsageDate { get => _usageDate; set => _usageDate = value; }
        public decimal CostAmount { get => _costAmount; set => _costAmount = value; }
        public decimal AvgUtilisation { get => _avgUtilisation; set => _avgUtilisation = value; }
    }
}