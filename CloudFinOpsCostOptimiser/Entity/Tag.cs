namespace CloudFinOpsCostOptimiser.Entity
{
    public class Tag
    {
        private int _tagId;
        private int? _teamId;
        private string _tagKey = string.Empty;
        private string _tagValue = string.Empty;

        public Tag() { }

        public Tag(int tagId, int? teamId, string tagKey, string tagValue)
        {
            _tagId = tagId;
            _teamId = teamId;
            _tagKey = tagKey;
            _tagValue = tagValue;
        }

        public int TagId { get => _tagId; set => _tagId = value; }
        public int? TeamId { get => _teamId; set => _teamId = value; }
        public string TagKey { get => _tagKey; set => _tagKey = value; }
        public string TagValue { get => _tagValue; set => _tagValue = value; }
    }
}