namespace CloudFinOpsCostOptimiser.Entity
{
    public class CloudAccount
    {
        private int _accountId;
        private string _accountCode = string.Empty;
        private string _accountName = string.Empty;
        private string _provider = string.Empty;
        private string _status = "Active";

        public CloudAccount() { }

        public CloudAccount(int accountId, string accountCode, string accountName, string provider, string status)
        {
            _accountId = accountId;
            _accountCode = accountCode;
            _accountName = accountName;
            _provider = provider;
            _status = status;
        }

        public int AccountId { get => _accountId; set => _accountId = value; }
        public string AccountCode { get => _accountCode; set => _accountCode = value; }
        public string AccountName { get => _accountName; set => _accountName = value; }
        public string Provider { get => _provider; set => _provider = value; }
        public string Status { get => _status; set => _status = value; }
    }
}