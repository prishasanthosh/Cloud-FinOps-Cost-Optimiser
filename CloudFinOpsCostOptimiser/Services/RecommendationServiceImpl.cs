using CloudFinOpsCostOptimiser.Dao;
using CloudFinOpsCostOptimiser.Entity;
using CloudFinOpsCostOptimiser.Exceptions;

namespace CloudFinOpsCostOptimiser.Services
{
    public class RecommendationServiceImpl : IRecommendationService
    {
        private readonly IRecommendationDao _recDao;
        private readonly IAccountResourceDao _accountResourceDao;
        private readonly ICostDao _costDao;

        public RecommendationServiceImpl()
            : this(new RecommendationDaoImpl(), new AccountResourceDaoImpl(), new CostDaoImpl()) { }

        public RecommendationServiceImpl(IRecommendationDao recDao, IAccountResourceDao accountResourceDao, ICostDao costDao)
        {
            _recDao = recDao;
            _accountResourceDao = accountResourceDao;
            _costDao = costDao;
        }

        public Recommendation CreateRecommendation(int resourceId, string recommendationType, string description, decimal estimatedMonthlySavings)
        {
            if (resourceId <= 0)
            {
                throw new ValidationException("Resource ID must be positive.");
            }

            if (string.IsNullOrWhiteSpace(recommendationType) || string.IsNullOrWhiteSpace(description))
            {
                throw new ValidationException("Recommendation type and description are required.");
            }

            if (estimatedMonthlySavings < 0)
            {
                throw new ValidationException("Estimated monthly savings cannot be negative.");
            }

            if (_accountResourceDao.GetResourceById(resourceId) == null)
            {
                throw new EntityNotFoundException($"Resource with ID {resourceId} was not found.");
            }

            var rec = new Recommendation(0, resourceId, recommendationType.Trim(), description.Trim(), estimatedMonthlySavings, "Open", DateTime.Now, null);
            return _recDao.AddRecommendation(rec);
        }

        public List<Recommendation> GenerateLowUtilisationRecommendations(decimal utilisationThreshold = 30.00m)
        {
            if (utilisationThreshold <= 0 || utilisationThreshold > 100)
            {
                throw new ValidationException("Utilisation threshold must be between 1 and 100.");
            }

            var lowUtilResources = _costDao.GetLowUtilisationResources(utilisationThreshold);
            var existingRecs = _recDao.GetAllRecommendations();
            var created = new List<Recommendation>();

            foreach (var (resourceId, avgUtil) in lowUtilResources)
            {
                bool alreadyOpenOrAccepted = existingRecs.Any(r =>
                    r.ResourceId == resourceId && (r.Status == "Open" || r.Status == "Accepted"));

                if (alreadyOpenOrAccepted) continue;

                Resource? res = _accountResourceDao.GetResourceById(resourceId);
                string resName = res?.ResourceName ?? $"Resource #{resourceId}";
                var rec = new Recommendation(
                    0,
                    resourceId,
                    "Rightsize Low-Utilisation Resource",
                    $"Resource '{resName}' averaged {avgUtil:F2}% utilisation (below {utilisationThreshold:F2}%). Consider downsizing or scheduling.",
                    75.00m,
                    "Open",
                    DateTime.Now,
                    null
                );
                created.Add(_recDao.AddRecommendation(rec));
            }

            return created;
        }

        public List<Recommendation> GetAllRecommendations() => _recDao.GetAllRecommendations();

        public Recommendation AcceptRecommendation(int recommendationId)
        {
            Recommendation rec = _recDao.GetRecommendationById(recommendationId)
                ?? throw new EntityNotFoundException($"Recommendation with ID {recommendationId} was not found.");

            if (!rec.Status.Equals("Open", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidRecommendationStateException(
                    $"Cannot accept recommendation #{recommendationId} because its current status is '{rec.Status}' (expected 'Open').");
            }

            _recDao.UpdateRecommendationStatus(recommendationId, "Accepted");
            rec.Status = "Accepted";
            rec.UpdatedAt = DateTime.Now;
            return rec;
        }

        public Recommendation RejectRecommendation(int recommendationId)
        {
            Recommendation rec = _recDao.GetRecommendationById(recommendationId)
                ?? throw new EntityNotFoundException($"Recommendation with ID {recommendationId} was not found.");

            if (!rec.Status.Equals("Open", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidRecommendationStateException(
                    $"Cannot reject recommendation #{recommendationId} because its current status is '{rec.Status}' (expected 'Open').");
            }

            _recDao.UpdateRecommendationStatus(recommendationId, "Rejected");
            rec.Status = "Rejected";
            rec.UpdatedAt = DateTime.Now;
            return rec;
        }

        public Recommendation ApplyRecommendation(int recommendationId)
        {
            Recommendation rec = _recDao.GetRecommendationById(recommendationId)
                ?? throw new EntityNotFoundException($"Recommendation with ID {recommendationId} was not found.");

            // BR4: A recommendation can only be applied after it has been accepted
            if (!rec.Status.Equals("Accepted", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidRecommendationStateException(
                    $"BR4 Violation: Recommendation #{recommendationId} cannot be applied while in '{rec.Status}' state. Accept it first.");
            }

            _recDao.ApplyRecommendationTransaction(recommendationId, rec.ResourceId);
            rec.Status = "Applied";
            rec.UpdatedAt = DateTime.Now;
            return rec;
        }
    }
}