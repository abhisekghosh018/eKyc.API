using RabbitMQ.Client;

namespace eKyc.API.RabbitMQConfig
{
    public interface IRabbitMqConnection
    {
        Task<IConnection> GetConnectionAsync();
    }
}
