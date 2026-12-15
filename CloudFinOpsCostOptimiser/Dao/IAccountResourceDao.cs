using CloudFinOpsCostOptimiser.Entity;

namespace CloudFinOpsCostOptimiser.Dao
{
    public interface IAccountResourceDao
    {
        CloudAccount AddCloudAccount(CloudAccount account);
        List<CloudAccount> GetAllCloudAccounts();
        CloudAccount? GetCloudAccountById(int accountId);

        Team AddTeam(Team team);
        List<Team> GetAllTeams();
        Team? GetTeamById(int teamId);
        Team? GetTeamByName(string teamName);

        Resource AddResource(Resource resource);
        List<Resource> GetAllResources();
        Resource? GetResourceById(int resourceId);

        Tag CreateOrGetTag(string tagKey, string tagValue, int? teamId);
        void AssignTagToResource(int resourceId, int tagId, bool isTeamTag);
        List<Tag> GetTagsForResource(int resourceId);
        string GetAllocatedTeamNameForResource(int resourceId);
    }
}