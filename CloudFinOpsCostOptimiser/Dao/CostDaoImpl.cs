using CloudFinOpsCostOptimiser.Entity;
using CloudFinOpsCostOptimiser.Util;
using Microsoft.Data.SqlClient;

namespace CloudFinOpsCostOptimiser.Dao
{
    public class CostDaoImpl : ICostDao
    {
        private readonly SqlConnection _connection;

        public CostDaoImpl()
        {
            _connection = DbConnectionUtil.GetConnection();
        }

        public bool CostRecordExists(int resourceId, DateTime usageDate)
        {
            const string sql = "SELECT COUNT(1) FROM dbo.DailyCostRecords WHERE resource_id = @resId AND usage_date = @date;";
            using SqlCommand cmd = new SqlCommand(sql, _connection);
            cmd.Parameters.AddWithValue("@resId", resourceId);
            cmd.Parameters.AddWithValue("@date", usageDate.Date);

            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public DailyCostRecord AddDailyCostRecord(DailyCostRecord record)
        {
            const string sql = @"
                INSERT INTO dbo.DailyCostRecords (resource_id, usage_date, cost_amount, avg_utilisation)
                OUTPUT INSERTED.cost_id
                VALUES (@resId, @date, @cost, @util);";

            using SqlCommand cmd = new SqlCommand(sql, _connection);
            cmd.Parameters.AddWithValue("@resId", record.ResourceId);
            cmd.Parameters.AddWithValue("@date", record.UsageDate.Date);
            cmd.Parameters.AddWithValue("@cost", record.CostAmount);
            cmd.Parameters.AddWithValue("@util", record.AvgUtilisation);

            record.CostId = Convert.ToInt32(cmd.ExecuteScalar());
            return record;
        }

        public List<DailyCostRecord> GetCostRecordsByResource(int resourceId)
        {
            const string sql = @"
                SELECT cost_id, resource_id, usage_date, cost_amount, avg_utilisation
                FROM dbo.DailyCostRecords
                WHERE resource_id = @resId
                ORDER BY usage_date;";

            var list = new List<DailyCostRecord>();
            using SqlCommand cmd = new SqlCommand(sql, _connection);
            cmd.Parameters.AddWithValue("@resId", resourceId);

            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new DailyCostRecord(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetDateTime(2),
                    reader.GetDecimal(3),
                    reader.GetDecimal(4)
                ));
            }
            return list;
        }

        public List<TeamMonthlyCostReport> GetTeamCostAllocation(string billingMonth)
        {
            const string sql = @"
                SELECT team_name, usage_month, resource_count, total_cost
                FROM dbo.vw_TeamMonthlyCost
                WHERE usage_month = @month
                ORDER BY total_cost DESC;";

            var list = new List<TeamMonthlyCostReport>();
            using SqlCommand cmd = new SqlCommand(sql, _connection);
            cmd.Parameters.AddWithValue("@month", billingMonth);

            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new TeamMonthlyCostReport(
                    reader.GetString(0),
                    reader.GetString(1),
                    reader.GetInt32(2),
                    reader.GetDecimal(3)
                ));
            }
            return list;
        }

        public decimal GetTeamMonthlySpend(int teamId, string billingMonth)
        {
            const string sql = @"
                SELECT COALESCE(SUM(dcr.cost_amount), 0.00)
                FROM dbo.DailyCostRecords dcr
                INNER JOIN dbo.ResourceTags rt ON dcr.resource_id = rt.resource_id
                INNER JOIN dbo.Tags tg ON rt.tag_id = tg.tag_id AND LOWER(tg.tag_key) = 'team'
                WHERE tg.team_id = @teamId
                  AND FORMAT(dcr.usage_date, 'yyyy-MM') = @month;";

            using SqlCommand cmd = new SqlCommand(sql, _connection);
            cmd.Parameters.AddWithValue("@teamId", teamId);
            cmd.Parameters.AddWithValue("@month", billingMonth);

            return Convert.ToDecimal(cmd.ExecuteScalar());
        }

        public List<(int ResourceId, decimal AvgUtilisation)> GetLowUtilisationResources(decimal thresholdPercent)
        {
            const string sql = @"
                SELECT resource_id, CAST(AVG(avg_utilisation) AS DECIMAL(5,2)) AS avg_util
                FROM dbo.DailyCostRecords
                GROUP BY resource_id
                HAVING AVG(avg_utilisation) < @threshold;";

            var list = new List<(int ResourceId, decimal AvgUtilisation)>();
            using SqlCommand cmd = new SqlCommand(sql, _connection);
            cmd.Parameters.AddWithValue("@threshold", thresholdPercent);

            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add((reader.GetInt32(0), reader.GetDecimal(1)));
            }
            return list;
        }
    }
}