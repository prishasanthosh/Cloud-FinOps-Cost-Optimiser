using CloudFinOpsCostOptimiser.Entity;
using CloudFinOpsCostOptimiser.Util;
using Microsoft.Data.SqlClient;

namespace CloudFinOpsCostOptimiser.Dao
{
    public class ReportDaoImpl : IReportDao
    {
        private readonly SqlConnection _connection;

        public ReportDaoImpl()
        {
            _connection = DbConnectionUtil.GetConnection();
        }

        public List<TeamMonthlyCostReport> GetMonthToDateCostPerTeam(string billingMonth)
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

        public List<ExpensiveResourceReport> GetTopTenExpensiveResources()
        {
            const string sql = @"
                SELECT TOP 10
                    resource_id,
                    resource_code,
                    resource_name,
                    resource_type,
                    account_name,
                    team_name,
                    total_cost,
                    CAST(overall_avg_utilisation AS DECIMAL(5,2))
                FROM dbo.vw_ResourceCostSummary
                ORDER BY total_cost DESC, resource_id ASC;";

            var list = new List<ExpensiveResourceReport>();
            using SqlCommand cmd = new SqlCommand(sql, _connection);
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new ExpensiveResourceReport(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetString(4),
                    reader.GetString(5),
                    reader.GetDecimal(6),
                    reader.GetDecimal(7)
                ));
            }
            return list;
        }

        public SavingsSummaryReport GetSavingsIdentifiedVsRealised()
        {
            const string sql = @"
                SELECT
                    COUNT(*),
                    COALESCE(SUM(CASE WHEN status <> 'Rejected' THEN estimated_monthly_savings ELSE 0.00 END), 0.00),
                    COALESCE(SUM(CASE WHEN status = 'Applied' THEN estimated_monthly_savings ELSE 0.00 END), 0.00),
                    COALESCE(SUM(CASE WHEN status IN ('Open', 'Accepted') THEN estimated_monthly_savings ELSE 0.00 END), 0.00)
                FROM dbo.Recommendations;";

            using SqlCommand cmd = new SqlCommand(sql, _connection);
            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new SavingsSummaryReport(
                    reader.GetInt32(0),
                    reader.GetDecimal(1),
                    reader.GetDecimal(2),
                    reader.GetDecimal(3)
                );
            }
            return new SavingsSummaryReport();
        }
    }
}