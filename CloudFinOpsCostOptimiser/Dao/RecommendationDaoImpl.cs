using CloudFinOpsCostOptimiser.Entity;
using CloudFinOpsCostOptimiser.Util;
using Microsoft.Data.SqlClient;

namespace CloudFinOpsCostOptimiser.Dao
{
    public class RecommendationDaoImpl : IRecommendationDao
    {
        private readonly SqlConnection _connection;

        public RecommendationDaoImpl()
        {
            _connection = DbConnectionUtil.GetConnection();
        }

        public Recommendation AddRecommendation(Recommendation recommendation)
        {
            const string sql = @"
                INSERT INTO dbo.Recommendations (resource_id, recommendation_type, description, estimated_monthly_savings, status)
                OUTPUT INSERTED.recommendation_id, INSERTED.created_at
                VALUES (@resId, @type, @desc, @savings, @status);";

            using SqlCommand cmd = new SqlCommand(sql, _connection);
            cmd.Parameters.AddWithValue("@resId", recommendation.ResourceId);
            cmd.Parameters.AddWithValue("@type", recommendation.RecommendationType);
            cmd.Parameters.AddWithValue("@desc", recommendation.Description);
            cmd.Parameters.AddWithValue("@savings", recommendation.EstimatedMonthlySavings);
            cmd.Parameters.AddWithValue("@status", recommendation.Status);

            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                recommendation.RecommendationId = reader.GetInt32(0);
                recommendation.CreatedAt = reader.GetDateTime(1);
            }
            return recommendation;
        }

        public Recommendation? GetRecommendationById(int recommendationId)
        {
            const string sql = @"
                SELECT recommendation_id, resource_id, recommendation_type, description, estimated_monthly_savings, status, created_at, updated_at
                FROM dbo.Recommendations
                WHERE recommendation_id = @id;";

            using SqlCommand cmd = new SqlCommand(sql, _connection);
            cmd.Parameters.AddWithValue("@id", recommendationId);

            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Recommendation(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetDecimal(4),
                    reader.GetString(5),
                    reader.GetDateTime(6),
                    reader.IsDBNull(7) ? null : reader.GetDateTime(7)
                );
            }
            return null;
        }

        public List<Recommendation> GetAllRecommendations()
        {
            const string sql = @"
                SELECT recommendation_id, resource_id, recommendation_type, description, estimated_monthly_savings, status, created_at, updated_at
                FROM dbo.Recommendations
                ORDER BY recommendation_id;";

            var list = new List<Recommendation>();
            using SqlCommand cmd = new SqlCommand(sql, _connection);
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Recommendation(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetDecimal(4),
                    reader.GetString(5),
                    reader.GetDateTime(6),
                    reader.IsDBNull(7) ? null : reader.GetDateTime(7)
                ));
            }
            return list;
        }

        public void UpdateRecommendationStatus(int recommendationId, string newStatus)
        {
            const string sql = @"
                UPDATE dbo.Recommendations
                SET status = @status, updated_at = SYSDATETIME()
                WHERE recommendation_id = @id;";

            using SqlCommand cmd = new SqlCommand(sql, _connection);
            cmd.Parameters.AddWithValue("@status", newStatus);
            cmd.Parameters.AddWithValue("@id", recommendationId);
            cmd.ExecuteNonQuery();
        }

        public void ApplyRecommendationTransaction(int recommendationId, int resourceId)
        {
            using SqlTransaction tx = _connection.BeginTransaction();
            try
            {
                const string updateRecSql = @"
                    UPDATE dbo.Recommendations
                    SET status = 'Applied', updated_at = SYSDATETIME()
                    WHERE recommendation_id = @recId;";

                using (SqlCommand recCmd = new SqlCommand(updateRecSql, _connection, tx))
                {
                    recCmd.Parameters.AddWithValue("@recId", recommendationId);
                    recCmd.ExecuteNonQuery();
                }

                const string updateResSql = @"
                    UPDATE dbo.Resources
                    SET status = 'Optimised'
                    WHERE resource_id = @resId;";

                using (SqlCommand resCmd = new SqlCommand(updateResSql, _connection, tx))
                {
                    resCmd.Parameters.AddWithValue("@resId", resourceId);
                    resCmd.ExecuteNonQuery();
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }
}