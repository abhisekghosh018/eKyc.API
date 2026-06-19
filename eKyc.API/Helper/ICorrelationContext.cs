namespace eKyc.API.Helper
{
    public interface ICorrelationContext
    {
        string CorrelationId { get; }
    }
}
