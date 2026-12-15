namespace CloudFinOpsCostOptimiser.Entity
{
    public class Resource
    {
        private int _resourceId;
        private int _accountId;
        private string _resourceCode = string.Empty;
        private string _resourceName = string.Empty;
        private string _resourceType = string.Empty;
        private string _region = string.Empty;
        private string _status = "Running";

        public Resource() { }

        public Resource(int resourceId, int accountId, string resourceCode, string resourceName, string resourceType, string region, string status)
        {
            _resourceId = resourceId;
            _accountId = accountId;
            _resourceCode = resourceCode;
            _resourceName = resourceName;
            _resourceType = resourceType;
            _region = region;
            _status = status;
        }

        public int ResourceId { get => _resourceId; set => _resourceId = value; }
        public int AccountId { get => _accountId; set => _accountId = value; }
        public string ResourceCode { get => _resourceCode; set => _resourceCode = value; }
        public string ResourceName { get => _resourceName; set => _resourceName = value; }
        public string ResourceType { get => _resourceType; set => _resourceType = value; }
        public string Region { get => _region; set => _region = value; }
        public string Status { get => _status; set => _status = value; }
    }
}