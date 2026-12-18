using CloudFinOpsCostOptimiser.Entity;
using CloudFinOpsCostOptimiser.Util;
using Microsoft.Data.SqlClient;

namespace CloudFinOpsCostOptimiser.Dao
{
    public class AccountResourceDaoImpl : IAccountResourceDao
    {
        private readonly SqlConnection _connection;

        public AccountResourceDaoImpl()
        {
            _connection = DbConnectionUtil.GetConnection();
        }

        public CloudAccount AddCloudAccount(CloudAccount account)
        {
            const string sql = @"
                INSERT INTO dbo.CloudAccounts (account_code, account_name, provider, status)
                OUTPUT INSERTED.account_id
                VALUES (@code, @name, @provider, @status);";

            using SqlCommand cmd = new SqlCommand(sql, _connection);
            cmd.Parameters.AddWithValue("@code", account.AccountCode);
            cmd.Parameters.AddWithValue("@name", account.AccountName);
            cmd.Parameters.AddWithValue("@provider", account.Provider);
            cmd.Parameters.AddWithValue("@status", account.Status);

            account.AccountId = Convert.ToInt32(cmd.ExecuteScalar());
            return account;
        }

        public List<CloudAccount> GetAllCloudAccounts()
        {
            const string sql = "SELECT account_id, account_code, account_name, provider, status FROM dbo.CloudAccounts ORDER BY account_id;";
            var list = new List<CloudAccount>();

            using SqlCommand cmd = new SqlCommand(sql, _connection);
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new CloudAccount(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetString(4)
                ));
            }
            return list;
        }

        public CloudAccount? GetCloudAccountById(int accountId)
        {
            const string sql = "SELECT account_id, account_code, account_name, provider, status FROM dbo.CloudAccounts WHERE account_id = @id;";
            using SqlCommand cmd = new SqlCommand(sql, _connection);
            cmd.Parameters.AddWithValue("@id", accountId);

            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new CloudAccount(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetString(4)
                );
            }
            return null;
        }

        public Team AddTeam(Team team)
        {
            const string sql = @"
                INSERT INTO dbo.Teams (team_name, owner_name, owner_email)
                OUTPUT INSERTED.team_id
                VALUES (@name, @owner, @email);";

            using SqlCommand cmd = new SqlCommand(sql, _connection);
            cmd.Parameters.AddWithValue("@name", team.TeamName);
            cmd.Parameters.AddWithValue("@owner", team.OwnerName);
            cmd.Parameters.AddWithValue("@email", team.OwnerEmail);

            team.TeamId = Convert.ToInt32(cmd.ExecuteScalar());
            return team;
        }

        public List<Team> GetAllTeams()
        {
            const string sql = "SELECT team_id, team_name, owner_name, owner_email FROM dbo.Teams ORDER BY team_id;";
            var list = new List<Team>();

            using SqlCommand cmd = new SqlCommand(sql, _connection);
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Team(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetString(3)
                ));
            }
            return list;
        }

        public Team? GetTeamById(int teamId)
        {
            const string sql = "SELECT team_id, team_name, owner_name, owner_email FROM dbo.Teams WHERE team_id = @id;";
            using SqlCommand cmd = new SqlCommand(sql, _connection);
            cmd.Parameters.AddWithValue("@id", teamId);

            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Team(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetString(3)
                );
            }
            return null;
        }

        public Team? GetTeamByName(string teamName)
        {
            const string sql = "SELECT team_id, team_name, owner_name, owner_email FROM dbo.Teams WHERE LOWER(team_name) = LOWER(@name);";
            using SqlCommand cmd = new SqlCommand(sql, _connection);
            cmd.Parameters.AddWithValue("@name", teamName);

            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Team(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetString(3)
                );
            }
            return null;
        }

        public Resource AddResource(Resource resource)
        {
            const string sql = @"
                INSERT INTO dbo.Resources (account_id, resource_code, resource_name, resource_type, region, status)
                OUTPUT INSERTED.resource_id
                VALUES (@accountId, @code, @name, @type, @region, @status);";

            using SqlCommand cmd = new SqlCommand(sql, _connection);
            cmd.Parameters.AddWithValue("@accountId", resource.AccountId);
            cmd.Parameters.AddWithValue("@code", resource.ResourceCode);
            cmd.Parameters.AddWithValue("@name", resource.ResourceName);
            cmd.Parameters.AddWithValue("@type", resource.ResourceType);
            cmd.Parameters.AddWithValue("@region", resource.Region);
            cmd.Parameters.AddWithValue("@status", resource.Status);

            resource.ResourceId = Convert.ToInt32(cmd.ExecuteScalar());
            return resource;
        }

        public List<Resource> GetAllResources()
        {
            const string sql = "SELECT resource_id, account_id, resource_code, resource_name, resource_type, region, status FROM dbo.Resources ORDER BY resource_id;";
            var list = new List<Resource>();

            using SqlCommand cmd = new SqlCommand(sql, _connection);
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Resource(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetString(4),
                    reader.GetString(5),
                    reader.GetString(6)
                ));
            }
            return list;
        }

        public Resource? GetResourceById(int resourceId)
        {
            const string sql = "SELECT resource_id, account_id, resource_code, resource_name, resource_type, region, status FROM dbo.Resources WHERE resource_id = @id;";
            using SqlCommand cmd = new SqlCommand(sql, _connection);
            cmd.Parameters.AddWithValue("@id", resourceId);

            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Resource(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetString(4),
                    reader.GetString(5),
                    reader.GetString(6)
                );
            }
            return null;
        }

        public Tag CreateOrGetTag(string tagKey, string tagValue, int? teamId)
        {
            const string selectSql = "SELECT tag_id, team_id, tag_key, tag_value FROM dbo.Tags WHERE LOWER(tag_key) = LOWER(@key) AND LOWER(tag_value) = LOWER(@val);";
            using (SqlCommand selectCmd = new SqlCommand(selectSql, _connection))
            {
                selectCmd.Parameters.AddWithValue("@key", tagKey);
                selectCmd.Parameters.AddWithValue("@val", tagValue);

                using SqlDataReader reader = selectCmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Tag(
                        reader.GetInt32(0),
                        reader.IsDBNull(1) ? null : reader.GetInt32(1),
                        reader.GetString(2),
                        reader.GetString(3)
                    );
                }
            }

            const string insertSql = @"
                INSERT INTO dbo.Tags (team_id, tag_key, tag_value)
                OUTPUT INSERTED.tag_id
                VALUES (@teamId, @key, @val);";

            using SqlCommand insertCmd = new SqlCommand(insertSql, _connection);
            insertCmd.Parameters.AddWithValue("@teamId", (object?)teamId ?? DBNull.Value);
            insertCmd.Parameters.AddWithValue("@key", tagKey);
            insertCmd.Parameters.AddWithValue("@val", tagValue);

            int tagId = Convert.ToInt32(insertCmd.ExecuteScalar());
            return new Tag(tagId, teamId, tagKey, tagValue);
        }

        public void AssignTagToResource(int resourceId, int tagId, bool isTeamTag)
        {
            using SqlTransaction tx = _connection.BeginTransaction();
            try
            {
                if (isTeamTag)
                {
                    const string deleteExistingTeamTag = @"
                        DELETE rt
                        FROM dbo.ResourceTags rt
                        INNER JOIN dbo.Tags t ON rt.tag_id = t.tag_id
                        WHERE rt.resource_id = @resId AND LOWER(t.tag_key) = 'team';";

                    using SqlCommand delCmd = new SqlCommand(deleteExistingTeamTag, _connection, tx);
                    delCmd.Parameters.AddWithValue("@resId", resourceId);
                    delCmd.ExecuteNonQuery();
                }

                const string mergeSql = @"
                    IF NOT EXISTS (SELECT 1 FROM dbo.ResourceTags WHERE resource_id = @resId AND tag_id = @tagId)
                    BEGIN
                        INSERT INTO dbo.ResourceTags (resource_id, tag_id) VALUES (@resId, @tagId);
                    END";

                using SqlCommand insCmd = new SqlCommand(mergeSql, _connection, tx);
                insCmd.Parameters.AddWithValue("@resId", resourceId);
                insCmd.Parameters.AddWithValue("@tagId", tagId);
                insCmd.ExecuteNonQuery();

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public List<Tag> GetTagsForResource(int resourceId)
        {
            const string sql = @"
                SELECT t.tag_id, t.team_id, t.tag_key, t.tag_value
                FROM dbo.Tags t
                INNER JOIN dbo.ResourceTags rt ON t.tag_id = rt.tag_id
                WHERE rt.resource_id = @resId;";

            var list = new List<Tag>();
            using SqlCommand cmd = new SqlCommand(sql, _connection);
            cmd.Parameters.AddWithValue("@resId", resourceId);

            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Tag(
                    reader.GetInt32(0),
                    reader.IsDBNull(1) ? null : reader.GetInt32(1),
                    reader.GetString(2),
                    reader.GetString(3)
                ));
            }
            return list;
        }

        public string GetAllocatedTeamNameForResource(int resourceId)
        {
            const string sql = @"
                SELECT COALESCE(teamAlloc.team_name, N'Unallocated')
                FROM dbo.Resources r
                OUTER APPLY (
                    SELECT TOP 1 tm.team_id, tm.team_name
                    FROM dbo.ResourceTags rt
                    INNER JOIN dbo.Tags tg
                        ON tg.tag_id = rt.tag_id
                       AND LOWER(tg.tag_key) = 'team'
                    INNER JOIN dbo.Teams tm
                        ON tm.team_id = tg.team_id
                    WHERE rt.resource_id = r.resource_id
                    ORDER BY rt.tag_id DESC
                ) teamAlloc
                WHERE r.resource_id = @resId;";

            using SqlCommand cmd = new SqlCommand(sql, _connection);
            cmd.Parameters.AddWithValue("@resId", resourceId);

            object? result = cmd.ExecuteScalar();
            return result?.ToString() ?? "Unallocated";
        }
    }
}