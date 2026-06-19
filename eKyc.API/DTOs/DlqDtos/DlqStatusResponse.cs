namespace eKyc.API.DTOs.DlqDtos
{
    public record DlqStatusResponse
    {
        public string QueueName { get; set; } = string.Empty;
        public uint ReadyMessages { get; set; }
        public uint ConsumerCount { get; set; }
        public DateTime RetrievedAt { get; set; }
    }
}
