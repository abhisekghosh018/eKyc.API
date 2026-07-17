namespace eKyc.API.Events
{
    public class UserCreatedEvent
    {
        public Guid Id { get; set; }
        public Guid MessageId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string CorrelationId { get; set; }
        public int RetryCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? FailureReason { get; set; }
    }
}
