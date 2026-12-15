using CloudFinOpsCostOptimiser.Dao;
using CloudFinOpsCostOptimiser.Entity;
using CloudFinOpsCostOptimiser.Exceptions;

namespace CloudFinOpsCostOptimiser.Services
{
    public class AccountResourceServiceImpl : IAccountResourceService
    {
        private readonly IAccountResourceDao _dao;

        public AccountResourceServiceImpl() : this(new AccountResourceDaoImpl()) { }

        public AccountResourceServiceImpl(IAccountResourceDao dao)
        {
            _dao = dao;
        }

        public CloudAccount RegisterCloudAccount(string accountCode, string accountName, string provider, string status = "Active")
        {
            if (string.IsNullOrWhiteSpace(accountCode) || string.IsNullOrWhiteSpace(accountName) || string.IsNullOrWhiteSpace(provider))
            {
                throw new ValidationException("Account code, account name, and provider are required.");
            }

            var account = new CloudAccount(0, accountCode.Trim(), accountName.Trim(), provider.Trim(), status.Trim());
            return _dao.AddCloudAccount(account);
        }

        public List<CloudAccount> GetAllCloudAccounts() => _dao.GetAllCloudAccounts();

        public Team RegisterTeam(string teamName, string ownerName, string ownerEmail)
        {
            if (string.IsNullOrWhiteSpace(teamName) || string.IsNullOrWhiteSpace(ownerName) || string.IsNullOrWhiteSpace(ownerEmail))
            {
                throw new ValidationException("Team name, owner name, and owner email are required.");
            }

            if (!ownerEmail.Contains('@'))
            {
                throw new ValidationException("Owner email must be a valid email address.");
            }

            var team = new Team(0, teamName.Trim(), ownerName.Trim(), ownerEmail.Trim());
            return _dao.AddTeam(team);
        }

        public List<Team> GetAllTeams() => _dao.GetAllTeams();

        public Resource RegisterResource(int accountId, string resourceCode, string resourceName, string resourceType, string region, string status = "Running")
        {
            if (accountId <= 0)
            {
                throw new ValidationException("Cloud account ID must be positive.");
            }

            if (string.IsNullOrWhiteSpace(resourceCode) || string.IsNullOrWhiteSpace(resourceName) ||
                string.IsNullOrWhiteSpace(resourceType) || string.IsNullOrWhiteSpace(region))
            {
                throw new ValidationException("Resource code, name, type, and region are required.");
            }

            if (_dao.GetCloudAccountById(accountId) == null)
            {
                throw new EntityNotFoundException($"Cloud account with ID {accountId} was not found.");
            }

            var resource = new Resource(0, accountId, resourceCode.Trim(), resourceName.Trim(), resourceType.Trim(), region.Trim(), status.Trim());
            return _dao.AddResource(resource);
        }

        public List<Resource> GetAllResources() => _dao.GetAllResources();

        public Tag TagResource(int resourceId, string tagKey, string tagValue)
        {
            if (resourceId <= 0)
            {
                throw new ValidationException("Resource ID must be positive.");
            }

            if (string.IsNullOrWhiteSpace(tagKey) || string.IsNullOrWhiteSpace(tagValue))
            {
                throw new ValidationException("Tag key and tag value cannot be empty.");
            }

            if (_dao.GetResourceById(resourceId) == null)
            {
                throw new EntityNotFoundException($"Resource with ID {resourceId} was not found.");
            }

            string cleanKey = tagKey.Trim();
            string cleanValue = tagValue.Trim();
            bool isTeamTag = cleanKey.Equals("team", StringComparison.OrdinalIgnoreCase);
            int? teamId = null;

            if (isTeamTag)
            {
                Team? team = _dao.GetTeamByName(cleanValue);
                if (team == null)
                {
                    throw new TeamAllocationException($"Cannot allocate resource to unknown team '{cleanValue}'. Register the team first.");
                }
                teamId = team.TeamId;
                cleanValue = team.TeamName;
            }

            Tag tag = _dao.CreateOrGetTag(cleanKey, cleanValue, teamId);
            _dao.AssignTagToResource(resourceId, tag.TagId, isTeamTag);
            return tag;
        }

        public List<Tag> GetResourceTags(int resourceId)
        {
            if (_dao.GetResourceById(resourceId) == null)
            {
                throw new EntityNotFoundException($"Resource with ID {resourceId} was not found.");
            }
            return _dao.GetTagsForResource(resourceId);
        }

        public string GetAllocatedTeamForResource(int resourceId)
        {
            if (_dao.GetResourceById(resourceId) == null)
            {
                throw new EntityNotFoundException($"Resource with ID {resourceId} was not found.");
            }
            return _dao.GetAllocatedTeamNameForResource(resourceId);
        }
    }
}