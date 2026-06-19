using eKyc.API.Common;
using eKyc.API.DTOs.DlqDtos;
using eKyc.API.Events;
using eKyc.API.Interface;
using eKyc.API.RabbitMQConfig;
using System.Text;
using System.Text.Json;

namespace eKyc.API.AppService
{
    public class DlqService : IDlqService
    {
        private readonly ILogger<DlqService> _logger;
        private readonly IRabbitMqConnection _rabbitMqConnection;

        public DlqService(ILogger<DlqService> logger, IRabbitMqConnection rabbitMqConnection)
        {
            _logger = logger;
            _rabbitMqConnection = rabbitMqConnection;
        }

        public async Task<DlqStatusResponse> GetDlqDataAsync()
        {
            await using var connection = await _rabbitMqConnection.GetConnectionAsync();
            _logger.LogInformation("Connected to RabbitMQ successfully.");
            await using var channel = await connection.CreateChannelAsync();
            _logger.LogInformation("Channel created successfully.");

            var queueInfo = channel.QueueDeclarePassiveAsync(QueueNames.UserCreatedSmtpDLQ);
            _logger.LogInformation("Queue information retrieved successfully.");

            var dlqStatus = new DlqStatusResponse
            {
                QueueName = QueueNames.UserCreatedSmtpDLQ,
                ReadyMessages = (uint)queueInfo.Result.MessageCount,
                ConsumerCount = (uint)queueInfo.Result.ConsumerCount,
                RetrievedAt = DateTime.UtcNow
            };
            _logger.LogInformation("DLQ status response created successfully.{0}", dlqStatus);
            return dlqStatus;
        }

        public async Task<UserCreatedEvent> GetFirstDlqDataAsync()
        {
            using var connection = await _rabbitMqConnection.GetConnectionAsync();
            _logger.LogInformation("Connected to RabbitMQ successfully.");

            using var channel = await connection.CreateChannelAsync();
            _logger.LogInformation("Channel created successfully.");

            var result = await channel.BasicGetAsync(QueueNames.UserCreatedSmtpDLQ, autoAck: false);

            if (result == null)
            {
                _logger.LogInformation("No messages found in the DLQ.");
                return null;
            }
            _logger.LogInformation("Message retrieved from DLQ successfully. Delivery Tag: {DeliveryTag}", result.DeliveryTag);
            var json = Encoding.UTF8.GetString(result.Body.ToArray());

            var message = JsonSerializer.Deserialize<UserCreatedEvent>(json);

            await channel.BasicNackAsync(deliveryTag: result.DeliveryTag, multiple: false, requeue: true);
            _logger.LogInformation("Message returned back to DLQ. Delivery Tag: {DeliveryTag}", result.DeliveryTag);

            return message;
        }
    }
}
