using CloudFinOpsCostOptimiser.Entity;
using CloudFinOpsCostOptimiser.Util;
using Microsoft.Data.SqlClient;

namespace CloudFinOpsCostOptimiser.Dao
{
    public class BudgetDaoImpl : IBudgetDao
    {
        private readonly SqlConnection _connection;

        public BudgetDaoImpl()
        {
            _connection = DbConnectionUtil.GetConnection();
        }

        public Budget UpsertBudget(Budget budget)
        {
            const string checkSql = "SELECT budget_id FROM dbo.Budgets WHERE team_id = @teamId AND budget_month = @month;";
            int? existingId = null;

            using (SqlCommand checkCmd = new SqlCommand(checkSql, _connection))
            {
                checkCmd.Parameters.AddWithValue("@teamId", budget.TeamId);
                checkCmd.Parameters.AddWithValue("@month", budget.BudgetMonth);
                object? res = checkCmd.ExecuteScalar();
                if (res != null) existingId = Convert.ToInt32(res);
            }

            if (existingId.HasValue)
            {
                const string updateSql = @"
                    UPDATE dbo.Budgets
                    SET monthly_limit = @limit, threshold_percent = @threshold
                    WHERE budget_id = @id;";

                using SqlCommand updCmd = new SqlCommand(updateSql, _connection);
                updCmd.Parameters.AddWithValue("@limit", budget.MonthlyLimit);
                updCmd.Parameters.AddWithValue("@threshold", budget.ThresholdPercent);
                updCmd.Parameters.AddWithValue("@id", existingId.Value);
                updCmd.ExecuteNonQuery();

                budget.BudgetId = existingId.Value;
                return budget;
            }

            const string insertSql = @"
                INSERT INTO dbo.Budgets (team_id, budget_month, monthly_limit, threshold_percent)
                OUTPUT INSERTED.budget_id
                VALUES (@teamId, @month, @limit, @threshold);";

            using SqlCommand insCmd = new SqlCommand(insertSql, _connection);
            insCmd.Parameters.AddWithValue("@teamId", budget.TeamId);
            insCmd.Parameters.AddWithValue("@month", budget.BudgetMonth);
            insCmd.Parameters.AddWithValue("@limit", budget.MonthlyLimit);
            insCmd.Parameters.AddWithValue("@threshold", budget.ThresholdPercent);

            budget.BudgetId = Convert.ToInt32(insCmd.ExecuteScalar());
            return budget;
        }

        public Budget? GetBudgetByTeamAndMonth(int teamId, string budgetMonth)
        {
            const string sql = @"
                SELECT budget_id, team_id, budget_month, monthly_limit, threshold_percent
                FROM dbo.Budgets
                WHERE team_id = @teamId AND budget_month = @month;";

            using SqlCommand cmd = new SqlCommand(sql, _connection);
            cmd.Parameters.AddWithValue("@teamId", teamId);
            cmd.Parameters.AddWithValue("@month", budgetMonth);

            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Budget(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetString(2),
                    reader.GetDecimal(3),
                    reader.GetDecimal(4)
                );
            }
            return null;
        }

        public List<Budget> GetAllBudgets()
        {
            const string sql = "SELECT budget_id, team_id, budget_month, monthly_limit, threshold_percent FROM dbo.Budgets ORDER BY budget_month DESC, team_id;";
            var list = new List<Budget>();

            using SqlCommand cmd = new SqlCommand(sql, _connection);
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Budget(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetString(2),
                    reader.GetDecimal(3),
                    reader.GetDecimal(4)
                ));
            }
            return list;
        }

        public bool AlertExists(int budgetId, string alertMonth, decimal thresholdPercent)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM dbo.Alerts
                WHERE budget_id = @budgetId
                  AND alert_month = @month
                  AND threshold_percent = @threshold;";

            using SqlCommand cmd = new SqlCommand(sql, _connection);
            cmd.Parameters.AddWithValue("@budgetId", budgetId);
            cmd.Parameters.AddWithValue("@month", alertMonth);
            cmd.Parameters.AddWithValue("@threshold", thresholdPercent);

            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public Alert AddAlert(Alert alert)
        {
            const string sql = @"
                INSERT INTO dbo.Alerts (budget_id, alert_month, threshold_percent, actual_spend, consumed_percent, message)
                OUTPUT INSERTED.alert_id, INSERTED.raised_at
                VALUES (@budgetId, @month, @threshold, @spend, @consumed, @msg);";

            using SqlCommand cmd = new SqlCommand(sql, _connection);
            cmd.Parameters.AddWithValue("@budgetId", alert.BudgetId);
            cmd.Parameters.AddWithValue("@month", alert.AlertMonth);
            cmd.Parameters.AddWithValue("@threshold", alert.ThresholdPercent);
            cmd.Parameters.AddWithValue("@spend", alert.ActualSpend);
            cmd.Parameters.AddWithValue("@consumed", alert.ConsumedPercent);
            cmd.Parameters.AddWithValue("@msg", alert.Message);

            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                alert.AlertId = reader.GetInt32(0);
                alert.RaisedAt = reader.GetDateTime(1);
            }
            return alert;
        }

        public List<Alert> GetAlertsByMonth(string alertMonth)
        {
            const string sql = @"
                SELECT alert_id, budget_id, alert_month, threshold_percent, actual_spend, consumed_percent, message, raised_at
                FROM dbo.Alerts
                WHERE alert_month = @month
                ORDER BY raised_at DESC;";

            var list = new List<Alert>();
            using SqlCommand cmd = new SqlCommand(sql, _connection);
            cmd.Parameters.AddWithValue("@month", alertMonth);

            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Alert(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetString(2),
                    reader.GetDecimal(3),
                    reader.GetDecimal(4),
                    reader.GetDecimal(5),
                    reader.GetString(6),
                    reader.GetDateTime(7)
                ));
            }
            return list;
        }
    }
}