namespace CloudFinOpsCostOptimiser.Exceptions
{
    public class FinOpsException : Exception
    {
        public FinOpsException() { }
        public FinOpsException(string message) : base(message) { }
        public FinOpsException(string message, Exception innerException) : base(message, innerException) { }
    }
}