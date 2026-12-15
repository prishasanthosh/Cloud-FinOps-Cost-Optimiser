namespace CloudFinOpsCostOptimiser.Exceptions
{
    public class DuplicateCostRecordException : FinOpsException
    {
        public DuplicateCostRecordException(string message) : base(message) { }
    }
}