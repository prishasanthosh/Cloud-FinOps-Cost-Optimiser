using CloudFinOpsCostOptimiser.Entity;

namespace CloudFinOpsCostOptimiser.Dao
{
    public interface IRecommendationDao
    {
        Recommendation AddRecommendation(Recommendation recommendation);
        Recommendation? GetRecommendationById(int recommendationId);
        List<Recommendation> GetAllRecommendations();
        void UpdateRecommendationStatus(int recommendationId, string newStatus);
        void ApplyRecommendationTransaction(int recommendationId, int resourceId);
    }
}