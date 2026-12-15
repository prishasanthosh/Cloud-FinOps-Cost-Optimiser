namespace CloudFinOpsCostOptimiser.Entity
{
    public class Team
    {
        private int _teamId;
        private string _teamName = string.Empty;
        private string _ownerName = string.Empty;
        private string _ownerEmail = string.Empty;

        public Team() { }

        public Team(int teamId, string teamName, string ownerName, string ownerEmail)
        {
            _teamId = teamId;
            _teamName = teamName;
            _ownerName = ownerName;
            _ownerEmail = ownerEmail;
        }

        public int TeamId { get => _teamId; set => _teamId = value; }
        public string TeamName { get => _teamName; set => _teamName = value; }
        public string OwnerName { get => _ownerName; set => _ownerName = value; }
        public string OwnerEmail { get => _ownerEmail; set => _ownerEmail = value; }
    }
}