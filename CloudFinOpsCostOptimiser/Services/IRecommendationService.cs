using CloudFinOpsCostOptimiser.Entity;

namespace CloudFinOpsCostOptimiser.Services
{
    public interface IRecommendationService
    {
        Recommendation CreateRecommendation(int resourceId, string recommendationType, string description, decimal estimatedMonthlySavings);
        List<Recommendation> GenerateLowUtilisationRecommendations(decimal utilisationThreshold = 30.00m);
        List<Recommendation> GetAllRecommendations();
        Recommendation AcceptRecommendation(int recommendationId);
        Recommendation RejectRecommendation(int recommendationId);
        Recommendation ApplyRecommendation(int recommendationId);
    }
}