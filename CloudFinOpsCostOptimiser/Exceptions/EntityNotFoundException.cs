namespace CloudFinOpsCostOptimiser.Exceptions
{
    public class EntityNotFoundException : FinOpsException
    {
        public EntityNotFoundException(string message) : base(message) { }
    }
}