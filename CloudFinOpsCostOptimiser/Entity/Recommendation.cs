namespace CloudFinOpsCostOptimiser.Entity
{
    public class Recommendation
    {
        private int _recommendationId;
        private int _resourceId;
        private string _recommendationType = string.Empty;
        private string _description = string.Empty;
        private decimal _estimatedMonthlySavings;
        private string _status = "Open";
        private DateTime _createdAt;
        private DateTime? _updatedAt;

        public Recommendation() { }

        public Recommendation(int recommendationId, int resourceId, string recommendationType, string description, decimal estimatedMonthlySavings, string status, DateTime createdAt, DateTime? updatedAt)
        {
            _recommendationId = recommendationId;
            _resourceId = resourceId;
            _recommendationType = recommendationType;
            _description = description;
            _estimatedMonthlySavings = estimatedMonthlySavings;
            _status = status;
            _createdAt = createdAt;
            _updatedAt = updatedAt;
        }

        public int RecommendationId { get => _recommendationId; set => _recommendationId = value; }
        public int ResourceId { get => _resourceId; set => _resourceId = value; }
        public string RecommendationType { get => _recommendationType; set => _recommendationType = value; }
        public string Description { get => _description; set => _description = value; }
        public decimal EstimatedMonthlySavings { get => _estimatedMonthlySavings; set => _estimatedMonthlySavings = value; }
        public string Status { get => _status; set => _status = value; }
        public DateTime CreatedAt { get => _createdAt; set => _createdAt = value; }
        public DateTime? UpdatedAt { get => _updatedAt; set => _updatedAt = value; }
    }
}