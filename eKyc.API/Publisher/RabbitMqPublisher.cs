using eKyc.API.Common;
using eKyc.API.Events;
using eKyc.API.RabbitMQConfig;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace eKyc.API.Publisher
{
    public class RabbitMqPublisher
    {
        private readonly IConfiguration _configuration;
        private readonly IRabbitMqConnection _rabbitMqConnection;

        public RabbitMqPublisher(IConfiguration configuration, IRabbitMqConnection rabbitMqConnection)
        {
            _configuration = configuration;
            _rabbitMqConnection = rabbitMqConnection;
        }

        public async Task Publish(UserCreatedEvent message)
        {
            await using var connection = await _rabbitMqConnection.GetConnectionAsync();

            await using var channel = await connection.CreateChannelAsync();

            var args = new Dictionary<string, object>
            {
                { "x-dead-letter-exchange", "" },
                { "x-dead-letter-routing-key", QueueNames.UserCreatedDLQ }
            };

            var properties = new BasicProperties
            {
                Persistent = true,
                Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds())
            };


            // publish logic goes here (e.g. declare exchange/queue and basic publish using channel)

            await channel.QueueDeclareAsync(queue: QueueNames.UserCreated, durable: true, exclusive: false, autoDelete: false, arguments: args);
            var json = JsonSerializer.Serialize(message);
            var body = Encoding.UTF8.GetBytes(json);

            await channel.BasicPublishAsync(exchange: "", routingKey: QueueNames.UserCreated, mandatory: true, basicProperties: properties, body: body);
        }
    }
}
