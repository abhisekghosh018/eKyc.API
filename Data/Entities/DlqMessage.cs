namespace Data.Entities
{
    public class DlqMessage
    {
        public Guid Id { get; set; }
        public Guid MessageId { get; set; }
        public string CorrelationId { get; set; } = string.Empty;
        public Guid UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string QueueName { get; set; } = string.Empty;
        public string FailureReason { get; set; } = string.Empty;
        public string Payload { get; set; } = string.Empty;
        public int RetryCount { get; set; }
        public int ReplayCount { get; set; }
        public bool IsResolved { get; set; }
        public DateTime FailedAt { get; set; }
        public DateTime? ReplayedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
    }
}
