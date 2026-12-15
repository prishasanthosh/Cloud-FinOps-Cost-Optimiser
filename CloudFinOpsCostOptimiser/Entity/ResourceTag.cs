namespace CloudFinOpsCostOptimiser.Entity
{
    public class ResourceTag
    {
        private int _resourceId;
        private int _tagId;
        private DateTime _assignedAt;

        public ResourceTag() { }

        public ResourceTag(int resourceId, int tagId, DateTime assignedAt)
        {
            _resourceId = resourceId;
            _tagId = tagId;
            _assignedAt = assignedAt;
        }

        public int ResourceId { get => _resourceId; set => _resourceId = value; }
        public int TagId { get => _tagId; set => _tagId = value; }
        public DateTime AssignedAt { get => _assignedAt; set => _assignedAt = value; }
    }
}