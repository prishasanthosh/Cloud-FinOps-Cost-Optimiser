using CloudFinOpsCostOptimiser.Entity;

namespace CloudFinOpsCostOptimiser.Services
{
    public interface IAccountResourceService
    {
        CloudAccount RegisterCloudAccount(string accountCode, string accountName, string provider, string status = "Active");
        List<CloudAccount> GetAllCloudAccounts();

        Team RegisterTeam(string teamName, string ownerName, string ownerEmail);
        List<Team> GetAllTeams();

        Resource RegisterResource(int accountId, string resourceCode, string resourceName, string resourceType, string region, string status = "Running");
        List<Resource> GetAllResources();

        Tag TagResource(int resourceId, string tagKey, string tagValue);
        List<Tag> GetResourceTags(int resourceId);
        string GetAllocatedTeamForResource(int resourceId);
    }
}