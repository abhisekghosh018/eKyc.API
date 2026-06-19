namespace eKyc.API.Common
{
    public static class QueueNames
    {
        public const string UserCreated = "user-created";
        public const string UserCreatedDLQ = "user-created-dlq";
        public const string UserCreatedSmtpDLQ = "user-created_smtp-dlq";
    }
}
